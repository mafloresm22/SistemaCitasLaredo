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
    public class GestionarTipoConsulta(ITipoConsultaRepositorio iTipoConsulta, IDataAccess iDataAccess, ILogger<GestionarTipoConsulta> logger) : BaseService
    {
        private readonly ITipoConsultaRepositorio _iTipoConsultaRepositorio = iTipoConsulta;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarTipoConsulta> _logger = logger;

        public async Task<int> CrearTipoConsultaServicioAsync(TipoConsultaCrearDto tipoConsultaCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionTipoConsultaNormalizada = NormalizarCampo(tipoConsultaCrearDto.Descripcion);

            var tipoConsultaExistente = await _iTipoConsultaRepositorio.VerificarSiTipoConsultaExistePorDescripcionAsync(tipoConsultaCrearDto.Descripcion);
            if (tipoConsultaExistente)
            {
                _logger.LogInformation("El tipo de consulta ya existe. La creacion finalizo");
                throw new ExcepcionTipoConsulta($"{ExcepcionTipoConsulta.ERROR_DE_DUPLICACION_DE_TIPO_CONSULTA}{tipoConsultaCrearDto.Descripcion}");
            }

            _logger.LogInformation("Creando tipo de consulta...");
            var tipoConsulta = new TipoConsulta
            {
                Descripcion = descripcionTipoConsultaNormalizada,
                Estado = (EstadoGeneral)tipoConsultaCrearDto.Estado
            };
            tipoConsulta.ValidacionesTipoConsulta();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var idTipoConsulta = await _iTipoConsultaRepositorio.CrearTipoConsultaAsync(tipoConsulta);
                await _iDataAccess.TerminarTransaccionAsync();
                return idTipoConsulta;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear el tipo de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_CREACION_TIPO_CONSULTA, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear el tipo de consulta.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_CREACION_TIPO_CONSULTA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<TipoConsultaBuscarDto>> BuscarTipoConsultaServicioAsync(int? tipoConsultaId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando tipo de consulta con filtros...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros combinados
                // Se asume la existencia de ITipoConsultaRepositorio.BuscarTipoConsultaAsync
                var tiposConsulta = await _iTipoConsultaRepositorio.BuscarTipoConsultaAsync(tipoConsultaId, descripcion, estado);

                if (tiposConsulta != null && tiposConsulta.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    var buscarTiposDto = tiposConsulta.Select(c => new TipoConsultaBuscarDto
                    {
                        TipoConsultaId = c.TipoConsultaID,
                        Descripcion = c.Descripcion,
                        Estado = (int)c.Estado
                    }).ToList();
                    return buscarTiposDto;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: tipoConsultaId está presente. Verificamos si existe SÓLO por ID.
                if (tipoConsultaId.HasValue)
                {
                    // Búsqueda solo por ID.
                    var tipoSoloId = await _iTipoConsultaRepositorio.BuscarTipoConsultaAsync(tipoConsultaId, null, null);
                    var tipoUnico = tipoSoloId?.FirstOrDefault();

                    if (tipoUnico != null)
                    {
                        // Conflicto 2a: ID vs Descripción
                        // Se asume que el repositorio podría usar LIKE, por lo que usamos Contains en el diagnóstico para ser más flexible.
                        if (!string.IsNullOrEmpty(descripcion) && !tipoUnico.Descripcion.Contains(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {tipoConsultaId.Value} existe, pero la Descripción proporcionada '{descripcion}' no coincide con la real '{tipoUnico.Descripcion}'.");
                            throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_TIPO_CONSULTA);
                        }

                        // Conflicto 2b: ID vs Estado
                        if (estado.HasValue && tipoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {tipoConsultaId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{tipoUnico.Estado}'.");
                            throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_ID_Y_ESTADO_ASOCIADO_TIPO_CONSULTA);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado
                        var buscarTiposDto = tipoSoloId.Select(c => new TipoConsultaBuscarDto
                        {
                            TipoConsultaId = c.TipoConsultaID,
                            Descripcion = c.Descripcion,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarTiposDto;
                    }
                }

                // 3. FALLBACK: Si no se encontró nada en las búsquedas
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_BUSQUEDA_TIPO_CONSULTA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el tipo de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_BUSQUEDA_TIPO_CONSULTA, sqlEx);
            }
            catch (ExcepcionTipoConsulta)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el tipo de consulta.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_BUSQUEDA_TIPO_CONSULTA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarTipoConsultaServicioAsync(TipoConsultaEditarDto tipoConsultaEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionTipoConsultaNormalizada = NormalizarCampo(tipoConsultaEditarDto.Descripcion);

            var tipoConsultaExistente = await _iTipoConsultaRepositorio.BuscarTipoConsultaAsync(tipoConsultaEditarDto.TipoConsultaId);
            var tipoConsultaUnico = tipoConsultaExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (tipoConsultaUnico == null)
            {
                _logger.LogWarning("No se encontró el tipo de documento con ID {TipoConsultaId}.", tipoConsultaEditarDto.TipoConsultaId);
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_BUSQUEDA_TIPO_CONSULTA);
            }
            var tipoConsulta = new TipoConsulta
            {
                TipoConsultaID = tipoConsultaEditarDto.TipoConsultaId,
                Descripcion = descripcionTipoConsultaNormalizada,
                Estado = tipoConsultaUnico.Estado
            };
            tipoConsulta.ValidacionesTipoConsulta();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando tipo de consulta...");
                await _iTipoConsultaRepositorio.EditarTipoConsultaAsync(tipoConsulta);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al editar el tipo de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_EDICION_TIPO_CONSULTA, SqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al editar el tipo de consulta.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_EDICION_TIPO_CONSULTA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoTipoConsultaServicioAsync(int idTipoConsulta, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del tipo de consulta...");
                await _iTipoConsultaRepositorio.CambiarEstadoTipoConsultaAsync(idTipoConsulta, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar el estado del tipo de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_ELIMINACION_TIPO_CONSULTA, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al eliminar el tipo de consulta.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_ELIMINACION_TIPO_CONSULTA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<List<TipoConsultaListarDto>> ListarTipoConsultasPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Listando tipos de consulta por estado...");
                var tiposConsulta = await _iTipoConsultaRepositorio.ListarTipoConsultasPorEstadoAsync(estado);
                if (tiposConsulta == null || tiposConsulta.Count == 0)
                {
                    _logger.LogInformation("No se encontraron tipos de consulta del estado.");
                    throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_VISUALIZACION_TIPO_CONSULTA);
                }
                var listaTipoConsultaDto = tiposConsulta.Select(c => new TipoConsultaListarDto
                {
                    TipoConsultaId = c.TipoConsultaID,
                    Descripcion = c.Descripcion,
                }).ToList();
                return listaTipoConsultaDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar los tipos de consulta por el estado, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_VISUALIZACION_TIPO_CONSULTA, SqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar los tipos de consulta por el estado elegido.");
                throw new ExcepcionTipoConsulta(ExcepcionTipoConsulta.ERROR_DE_VISUALIZACION_TIPO_CONSULTA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
