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
    public class GestionarPeriodo(IPeriodoRepositorio iPeriodoRepositorio, IDataAccess iDataAccess, ILogger<GestionarPeriodo> logger)
    {
        private readonly IPeriodoRepositorio _iPeriodoRepositorio = iPeriodoRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarPeriodo> _logger = logger;

        public async Task CrearPeriodoServicioAsync(int anio)
        {
            await _iDataAccess.AbrirConexionAsync();

            try // Bloque contenedor para la lógica principal
            {
                string descripcionProxy = anio.ToString() + "01";

                var periodoExiste = await _iPeriodoRepositorio.VerificarSiPeriodoExistePorDescripcionAsync(descripcionProxy);

                if (periodoExiste)
                {
                    _logger.LogError("El periodo anual para el año {Anio} ya existe. La creación se finalizó.", anio);
                    // El throw aquí es seguro, el 'finally' cerrará la conexión.
                    throw new ExcepcionPeriodo($"{ExcepcionPeriodo.ERROR_DE_DUPLICACION_DE_PERIODO} para el año {anio}");
                }

                _logger.LogInformation("Creando periodos para el año {Anio}", anio);

                // Bloque try/catch para la TRANSACCIÓN
                try
                {
                    await _iDataAccess.IniciarTransaccionAsync();
                    await _iPeriodoRepositorio.CrearPeriodoAsync(anio);
                    await _iDataAccess.TerminarTransaccionAsync();
                }
                catch (SqlException SqlEx)
                {
                    await _iDataAccess.CancelarTransaccionAsync();
                    _logger.LogError(SqlEx, "Error al crear el periodo, el error tiene relación con la base de datos");
                    throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_CREACION, SqlEx);
                }
                catch (Exception ex)
                {
                    await _iDataAccess.CancelarTransaccionAsync();
                    _logger.LogError(ex, "Error al crear el periodo.");
                    throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_CREACION);
                }
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<IEnumerable<Periodo>> BuscarPeriodoAsync(int? periodoId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando periodo con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros
                var periodos = await _iPeriodoRepositorio.BuscarPeriodoAsync(periodoId, descripcion, estado);

                if (periodos != null && periodos.Any())
                {
                    return periodos;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: ID en conflicto con otros campos.
                if (periodoId.HasValue)
                {
                    // Buscamos el periodo SOLAMENTE por ID para verificar su existencia y obtener sus datos reales.
                    var periodosSoloId = await _iPeriodoRepositorio.BuscarPeriodoAsync(periodoId, null, null);
                    var periodoUnico = periodosSoloId?.FirstOrDefault();

                    if (periodoUnico != null)
                    {
                        // El ID es válido. Ahora, verificamos el conflicto con los demás filtros.

                        // Conflicto de Descripción: Si se proveyó la descripción Y no coincide.
                        if (!string.IsNullOrEmpty(descripcion) && !periodoUnico.Descripcion.Equals(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {periodoId.Value} existe, pero la descripción proporcionada '{descripcion}' no coincide con la real '{periodoUnico.Descripcion}'.");
                            // Se lanza la excepción específica para conflicto ID vs Descripción
                            throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_PERIODO);
                        }

                        // Conflicto de Estado: Si se proveyó el estado Y no coincide.
                        if (estado.HasValue && periodoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {periodoId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{periodoUnico.Estado}'.");
                            // Se lanza la excepción específica para conflicto ID vs Estado
                            throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_ID_Y_ESTADO_ASOCIADO_PERIODO);
                        }
                    }
                }

                // 3. CASO 2: Descripción en conflicto con el Estado (Solo si no se usó el ID).
                if (!periodoId.HasValue && !string.IsNullOrEmpty(descripcion) && estado.HasValue)
                {
                    // Búsqueda solo por Descripción. Si encuentra algo, la Descripción es correcta.
                    var periodoSoloDescripcion = await _iPeriodoRepositorio.BuscarPeriodoAsync(null, descripcion, null);

                    if (periodoSoloDescripcion != null && periodoSoloDescripcion.Any())
                    {
                        // La descripción es correcta. El conflicto es con el estado.
                        _logger.LogWarning($"La descripción del periodo '{descripcion}' es correcta, pero no coincide con el estado {estado.Value}.");
                        // Se mantiene el mensaje correcto que ya tenías
                        throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_PERIODO);
                    }
                }

                // 4. FALLBACK: Si no se encontró nada en las búsquedas específicas (ni con filtros, ni en granular)
                throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_BUSQUEDA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el periodo, el error tiene relación con la base de datos.");
                throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_BUSQUEDA);
            }
            catch (ExcepcionPeriodo)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el periodo.");
                throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_BUSQUEDA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoPeriodoServicioAsync(int periodoId, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del periodo...");
                await _iPeriodoRepositorio.CambiarEstadoPeriodoAsync(periodoId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar el estado del periodo, el error tiene relación con la base de datos");
                throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_ELIMINACION, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al cambiar el estado del periodo.");
                throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_ELIMINACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<List<PeriodoListarDto>> ListarPeriodosPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Listando periodos ...");
                var periodos = await _iPeriodoRepositorio.ListarPeriodosPorEstadoAsync(estado);
                if (periodos == null || periodos.Count == 0)
                {
                    _logger.LogWarning("No se encontraron periodos .");
                    throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_VISUALIZACION);
                }
                var listaPeriodosDto = periodos.Select(c => new PeriodoListarDto
                {
                    PeriodoId = c.PeriodoID,
                    Descripcion = c.Descripcion,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin
                }).ToList();
                return listaPeriodosDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar los periodos, el error tiene relación con la base de datos");
                throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_VISUALIZACION, SqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar los periodos.");
                throw new ExcepcionPeriodo(ExcepcionPeriodo.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
