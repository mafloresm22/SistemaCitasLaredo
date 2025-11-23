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
    public class GestionarConsultorio(IConsultorioRepositorio iConsultorioRepositorio, IDataAccess iDataAccess, ILogger<GestionarConsultorio> logger) : BaseService
    {
        private readonly IConsultorioRepositorio _iConsultorioRepositorio = iConsultorioRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarConsultorio> _logger = logger;

        public async Task<int> CrearConsultorioServicioAsync(ConsultorioCrearDto consultorioCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionConsultorioNormalizada = NormalizarCampo(consultorioCrearDto.Descripcion);

            var consultorioExistente = await _iConsultorioRepositorio.VerificarSiConsultorioExistePorNumeroAsync(consultorioCrearDto.Numero);
            if (consultorioExistente)
            {
                _logger.LogInformation("El consultorio ya existe. Creación cancelada.");
                throw new Exception("El consultorio con el número especificado ya existe.");
            }

            _logger.LogInformation("Iniciando creación de consultorio.");
            var consultorio = new Consultorio
            {
                Piso = consultorioCrearDto.Piso,
                Numero = consultorioCrearDto.Numero,
                Capacidad = consultorioCrearDto.Capacidad,
                Descripcion = descripcionConsultorioNormalizada,
                Estado = (EstadoGeneral)consultorioCrearDto.Estado
            };

            consultorio.ValidacionesConsultorio();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var idConsultorio = await _iConsultorioRepositorio.CrearConsultorioAsync(consultorio);
                await _iDataAccess.TerminarTransaccionAsync();
                return idConsultorio;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear el consultorio, el error tiene relación con la base de datos.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_CREACION_CONSULTORIO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear el consultorio.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_CREACION_CONSULTORIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<ConsultorioBuscarDto>> BuscarConsultorioServicioAsync(int? consultorioId = null, int? numero = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando consultorio con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros combinados
                var consultorios = await _iConsultorioRepositorio.BuscarConsultorioAsync(consultorioId, numero, descripcion, estado);

                if (consultorios != null && consultorios.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    var buscarConsultoriosDto = consultorios.Select(c => new ConsultorioBuscarDto
                    {
                        ConsultorioId = c.ConsultorioID,
                        Descripcion = c.Descripcion,
                        Piso = c.Piso,
                        Numero = c.Numero,
                        Capacidad = c.Capacidad,
                        Estado = (int)c.Estado
                    }).ToList();
                    return buscarConsultoriosDto;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: ConsultorioId está presente. Verificamos si existe SÓLO por ID.
                if (consultorioId.HasValue)
                {
                    // Búsqueda solo por ID.
                    var consultorioSoloId = await _iConsultorioRepositorio.BuscarConsultorioAsync(consultorioId, null, null, null);
                    var consultorioUnico = consultorioSoloId?.FirstOrDefault();

                    if (consultorioUnico != null)
                    {
                        // Conflicto 2a: ID vs Número
                        if (numero.HasValue && consultorioUnico.Numero != numero.Value)
                        {
                            _logger.LogWarning($"El ID {consultorioId.Value} existe, pero el Número proporcionado '{numero.Value}' no coincide con el real '{consultorioUnico.Numero}'.");
                            throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CONSULTORIO);
                        }

                        // Conflicto 2b: ID vs Descripción
                        if (!string.IsNullOrEmpty(descripcion) && !consultorioUnico.Descripcion.Equals(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {consultorioId.Value} existe, pero la Descripción proporcionada '{descripcion}' no coincide con la real '{consultorioUnico.Descripcion}'.");
                            throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CONSULTORIO);
                        }

                        // Conflicto 2c: ID vs Estado
                        if (estado.HasValue && consultorioUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {consultorioId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{consultorioUnico.Estado}'.");
                            throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_ID_Y_ESTADO_ASOCIADO_CONSULTORIO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado (el consultorio soloId)
                        var buscarConsultoriosDto = consultorioSoloId.Select(c => new ConsultorioBuscarDto
                        {
                            ConsultorioId = c.ConsultorioID,
                            Descripcion = c.Descripcion,
                            Piso = c.Piso,
                            Numero = c.Numero,
                            Capacidad = c.Capacidad,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarConsultoriosDto;
                    }
                }

                // 3. CASO 2: ConsultorioId NO está presente, pero Número SÍ está presente.
                if (!consultorioId.HasValue && numero.HasValue)
                {
                    // Búsqueda solo por Número.
                    var consultorioSoloNumero = await _iConsultorioRepositorio.BuscarConsultorioAsync(null, numero.Value, null, null);
                    var consultorioUnico = consultorioSoloNumero?.FirstOrDefault();

                    if (consultorioUnico != null)
                    {
                        // Conflicto 3a: Número vs Descripción
                        if (!string.IsNullOrEmpty(descripcion) && !consultorioUnico.Descripcion.Equals(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El Número '{numero.Value}' existe, pero la Descripción '{descripcion}' no coincide con la real '{consultorioUnico.Descripcion}'.");
                            throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CONSULTORIO);
                        }

                        // Conflicto 3b: Número vs Estado
                        if (estado.HasValue && consultorioUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El Número '{numero.Value}' es correcto, pero no coincide con el estado {estado.Value}.");
                            throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_ID_Y_ESTADO_ASOCIADO_CONSULTORIO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado
                        var buscarConsultoriosDto = consultorioSoloNumero.Select(c => new ConsultorioBuscarDto
                        {
                            ConsultorioId = c.ConsultorioID,
                            Descripcion = c.Descripcion,
                            Piso = c.Piso,
                            Numero = c.Numero,
                            Capacidad = c.Capacidad,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarConsultoriosDto;
                    }
                }

                // 4. CASO 3: Solo se usa Descripción (y no se usó ID ni Número).
                if (!consultorioId.HasValue && !numero.HasValue && !string.IsNullOrEmpty(descripcion))
                {
                    // Búsqueda solo por Descripción.
                    var consultorioSoloDescripcion = await _iConsultorioRepositorio.BuscarConsultorioAsync(null, null, descripcion, null);
                    var consultorioUnico = consultorioSoloDescripcion?.FirstOrDefault();

                    if (consultorioUnico != null)
                    {
                        if (estado.HasValue && consultorioUnico.Estado != estado.Value)
                        {
                            // Conflicto: Descripción vs Estado
                            _logger.LogWarning($"La descripción '{descripcion}' es correcta, pero no coincide con el estado {estado.Value}.");
                            throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_ID_Y_ESTADO_ASOCIADO_CONSULTORIO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado.
                        var buscarConsultoriosDto = consultorioSoloDescripcion.Select(c => new ConsultorioBuscarDto
                        {
                            ConsultorioId = c.ConsultorioID,
                            Descripcion = c.Descripcion,
                            Piso = c.Piso,
                            Numero = c.Numero,
                            Capacidad = c.Capacidad,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarConsultoriosDto;
                    }
                }

                // 5. FALLBACK: Si no se encontró nada en las búsquedas
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_BUSQUEDA_CONSULTORIO);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el consultorio, el error tiene relación con la base de datos.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_BUSQUEDA_CONSULTORIO, sqlEx);
            }
            catch (ExcepcionConsultorio)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el consultorio.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_BUSQUEDA_CONSULTORIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarConsultorioServicioAsync(ConsultorioEditarDto consultorioEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionConsultorioNormalizada = NormalizarCampo(consultorioEditarDto.Descripcion);

            var consultorioExistente = await _iConsultorioRepositorio.BuscarConsultorioAsync(consultorioEditarDto.ConsultorioId);
            var consultorioUnico = consultorioExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (consultorioUnico == null)
            {
                _logger.LogWarning("No se encontró el Consultorio con ID {ConsultorioId}.", consultorioEditarDto.ConsultorioId);
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_BUSQUEDA_CONSULTORIO);
            }
            var consultorio = new Consultorio
            {
                ConsultorioID = consultorioUnico.ConsultorioID,
                Piso = consultorioEditarDto.Piso,
                Numero = consultorioEditarDto.Numero,
                Capacidad = consultorioEditarDto.Capacidad,
                Descripcion = descripcionConsultorioNormalizada,
                Estado = consultorioUnico.Estado
            };
            consultorio.ValidacionesConsultorio();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Iniciando edición de consultorio.");
                await _iConsultorioRepositorio.EditarConsultorioAsync(consultorio);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el consultorio, el error tiene relación con la base de datos.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_EDICION_CONSULTORIO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar el consultorio.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_EDICION_CONSULTORIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoConsultorioServicioAsync(int consultorioId, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Iniciando eliminación de consultorio.");
                await _iConsultorioRepositorio.CambiarEstadoConsultorioAsync(consultorioId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al eliminar el consultorio, el error tiene relación con la base de datos.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_ELIMINACION_CONSULTORIO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al eliminar el consultorio.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_ELIMINACION_CONSULTORIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<List<ConsultorioListarDto>> ListarConsultoriosPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Iniciando listado de consultorios inactivos.");
                var listaConsultorios = await _iConsultorioRepositorio.ListarConsultoriosPorEstadoAsync(estado);
                if (listaConsultorios == null || listaConsultorios.Count == 0)
                {
                    _logger.LogInformation("No se encontraron consultorios inactivos.");
                    throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_VISUALIZACION_CONSULTORIO);
                }
                var listaConsultoriosDto = listaConsultorios.Select(c => new ConsultorioListarDto
                {
                    ConsultorioId = c.ConsultorioID,
                    Descripcion = c.Descripcion,
                    Piso = c.Piso,
                    Numero = c.Numero,
                    Capacidad = c.Capacidad,
                }).ToList();
                return listaConsultoriosDto;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al listar los consultorios, el error tiene relación con la base de datos.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_VISUALIZACION_CONSULTORIO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar los consultorios.");
                throw new ExcepcionConsultorio(ExcepcionConsultorio.ERROR_DE_VISUALIZACION_CONSULTORIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
