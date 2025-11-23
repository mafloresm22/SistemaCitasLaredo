using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarCargo(ICargoRepositorio iCargoRepositorio, IDataAccess iDataAccess, ILogger<GestionarCargo> logger) : BaseService
    {
        private readonly ICargoRepositorio _iCargoRepositorio = iCargoRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarCargo> _logger = logger;

        public async Task<int> CrearCargoServicioAsync(CargoCrearDto cargoCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();

            string descripcionCargoNormalizada = NormalizarCampo(cargoCrearDto.Descripcion);

            var cargoExistente = await _iCargoRepositorio.VerificarSiCargoExisteAsync(cargoCrearDto.Descripcion);
            if (cargoExistente)
            {
                _logger.LogInformation("El cargo ya existe. La creación se finalizo");
                throw new ExcepcionCargo($"{ExcepcionCargo.ERROR_DE_DUPLICACION_DE_CARGO}{cargoCrearDto.Descripcion}");
            }

            _logger.LogInformation($"Crear cargo existente");
            var cargo = new Cargo
            {
                Descripcion = descripcionCargoNormalizada,
                Estado = (EstadoGeneral)cargoCrearDto.Estado
            };
            cargo.ValidarCargo();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var cargoId = await _iCargoRepositorio.CrearCargoAsync(cargo);
                await _iDataAccess.TerminarTransaccionAsync();
                return cargoId;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear el cargo, el error tiene relación con la base de datos.");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_CREACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear el cargo");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_CREACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<Cargo>> BuscarCargoServicioAsync(int? cargoId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando cargo con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros
                var cargos = await _iCargoRepositorio.BuscarCargoAsync(cargoId, descripcion, estado);

                if (cargos != null && cargos.Any())
                {
                    return cargos;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: ID en conflicto con otros campos.
                if (cargoId.HasValue)
                {
                    // Buscamos el cargo SOLAMENTE por ID para verificar su existencia y obtener sus datos reales.
                    var cargosSoloId = await _iCargoRepositorio.BuscarCargoAsync(cargoId, null, null);
                    var cargoUnico = cargosSoloId?.FirstOrDefault();

                    if (cargoUnico != null)
                    {
                        // El ID es válido. Ahora, verificamos el conflicto con los demás filtros.

                        // Conflicto de Descripción: Si se proveyó la descripción Y no coincide.
                        if (!string.IsNullOrEmpty(descripcion) && !cargoUnico.Descripcion.Equals(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {cargoId.Value} existe, pero la descripción proporcionada '{descripcion}' no coincide con la real '{cargoUnico.Descripcion}'.");
                            // Se lanza la excepción específica para conflicto ID vs Descripción
                            throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CARGO);
                        }

                        // Conflicto de Estado: Si se proveyó el estado Y no coincide.
                        if (estado.HasValue && cargoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {cargoId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{cargoUnico.Estado}'.");
                            // Se lanza la excepción específica para conflicto ID vs Estado
                            throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_ID_Y_ESTADO_ASOCIADO_CARGO);
                        }
                    }
                }

                // 3. CASO 2: Descripción en conflicto con el Estado (Solo si no se usó el ID).
                if (!cargoId.HasValue && !string.IsNullOrEmpty(descripcion) && estado.HasValue)
                {
                    // Búsqueda solo por Descripción. Si encuentra algo, la Descripción es correcta.
                    var cargoSoloDescripcion = await _iCargoRepositorio.BuscarCargoAsync(null, descripcion, null);

                    if (cargoSoloDescripcion != null && cargoSoloDescripcion.Any())
                    {
                        // La descripción es correcta. El conflicto es con el estado.
                        _logger.LogWarning($"La descripción del cargo '{descripcion}' es correcta, pero no coincide con el estado {estado.Value}.");
                        // Se mantiene el mensaje correcto que ya tenías
                        throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_CARGO);
                    }
                }

                // 4. FALLBACK: Si no se encontró nada en las búsquedas específicas (ni con filtros, ni en granular)
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_BUSQUEDA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el cargo, el error tiene relación con la base de datos.");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_BUSQUEDA);
            }
            catch (ExcepcionCargo)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el cargo.");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_BUSQUEDA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarCargoServicioAsync(CargoEditarDto cargoEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();

            string descripcionCargoNormalizada = NormalizarCampo(cargoEditarDto.Descripcion);

            var cargoExistente = await _iCargoRepositorio.BuscarCargoAsync(cargoEditarDto.CargoID);

            // FIX B: Se usa FirstOrDefault para obtener el objeto y gestionar su posible ausencia.
            // Usamos el operador de navegación segura (?) para evitar NullReferenceException.
            var cargoUnico = cargoExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            // FIX C: Lanza excepción de negocio si no se encuentra. 
            // Esto será capturado por el controlador y devolverá un 404/400.
            if (cargoUnico == null)
            {
                _logger.LogWarning("No se encontró el Cargo con ID {CargoID}.", cargoEditarDto.CargoID);
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_BUSQUEDA);
            }
            var cargo = new Cargo
            {
                CargoID = cargoEditarDto.CargoID,
                Descripcion = descripcionCargoNormalizada,
                // FIX CLAVE: Asignar el estado existente para pasar la validación del Dominio.
                Estado = cargoUnico.Estado
            };
            cargo.ValidarCargo();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando cargo...");
                await _iCargoRepositorio.EditarCargoAsync(cargo);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el cargo, el error tiene relación con la base de datos.");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_EDICION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar el cargo");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_EDICION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoCargoServicioAsync(int cargoId, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del cargo...");
                await _iCargoRepositorio.CambiarEstadoCargoAsync(cargoId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                _logger.LogInformation($"Estado del cargo cambiado con éxito. ID del cargo: {cargoId}");
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar el estado del cargo, el error tiene relación con la base de datos.");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_ELIMINACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al cambiar estado del cargo");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_ELIMINACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<CargoListarDto>> ListarCargoPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var cargos = await _iCargoRepositorio.ListarCargosPorEstadoAsync(estado);
                if (cargos == null || cargos.Count == 0)
                {
                    _logger.LogInformation("No se encontraron cargos por el estado elegido.");
                    throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_VISUALIZACION);
                }
                var listaCargosDto = cargos.Select(c => new CargoListarDto
                {
                    CargoID = c.CargoID,
                    Descripcion = c.Descripcion
                }).ToList();

                return listaCargosDto;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al listar los cargos, el error tiene relación con la base de datos.");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_VISUALIZACION);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar los cargos.");
                throw new ExcepcionCargo(ExcepcionCargo.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

    }
}
