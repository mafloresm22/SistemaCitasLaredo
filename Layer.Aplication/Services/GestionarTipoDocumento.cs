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
    public class GestionarTipoDocumento(ITipoDocumentoRepositorio iTipoDocumentoRepositorio, IDataAccess iDataAccess, ILogger<GestionarTipoDocumento> logger) : BaseService
    {
        private readonly ITipoDocumentoRepositorio _iTipoDocumentoRepositorio = iTipoDocumentoRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarTipoDocumento> _logger = logger;

        public async Task<int> CrearTipoDocumentoServicioAsync(TipoDocumentoCrearDto tipoDocumentoCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionTipoDocumentoNormalizada = NormalizarCampo(tipoDocumentoCrearDto.Descripcion);

            var tipoDocumentoExistente = await _iTipoDocumentoRepositorio.VerificarSiTipoDocumentoExistePorDescripcionAsync(tipoDocumentoCrearDto.Descripcion);
            if (tipoDocumentoExistente)
            {
                _logger.LogInformation("El tipo de documento ya existe. La creación se finalizo");
                throw new ExcepcionTipoDocumento($"{ExcepcionTipoDocumento.ERROR_DE_DUPLICACION_DE_TIPO_DOCUMENTO}{tipoDocumentoCrearDto.Descripcion}");
            }
            _logger.LogInformation("Creando tipo de documento...");
            var tipoDocumento = new TipoDocumento
            {
                Descripcion = descripcionTipoDocumentoNormalizada,
                Estado = (EstadoGeneral)tipoDocumentoCrearDto.Estado
            };
            tipoDocumento.ValidacionesTipoDocumento();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var id = await _iTipoDocumentoRepositorio.CrearTipoDocumentoAsync(tipoDocumento);
                await _iDataAccess.TerminarTransaccionAsync();
                return id;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear el tipo de documento, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_CREACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear el tipo de documento");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_CREACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<TipoDocumento>> BuscarTipoDocumentoServicioAsync(int? tipoDocumentoId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando tipo documento con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros
                var tiposDocumentos = await _iTipoDocumentoRepositorio.BuscarTipoDocumentoAsync(tipoDocumentoId, descripcion, estado);

                if (tiposDocumentos != null && tiposDocumentos.Any())
                {
                    return tiposDocumentos;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: ID en conflicto con otros campos.
                if (tipoDocumentoId.HasValue)
                {
                    // Buscamos el cargo SOLAMENTE por ID para verificar su existencia y obtener sus datos reales.
                    var tipoDocumentoSoloId = await _iTipoDocumentoRepositorio.BuscarTipoDocumentoAsync(tipoDocumentoId, null, null);
                    var tipoDocumentoUnico = tipoDocumentoSoloId?.FirstOrDefault();

                    if (tipoDocumentoUnico != null)
                    {
                        // El ID es válido. Ahora, verificamos el conflicto con los demás filtros.

                        // Conflicto de Descripción: Si se proveyó la descripción Y no coincide.
                        if (!string.IsNullOrEmpty(descripcion) && !tipoDocumentoUnico.Descripcion.Equals(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {tipoDocumentoId.Value} existe, pero la descripción proporcionada '{descripcion}' no coincide con la real '{tipoDocumentoUnico.Descripcion}'.");
                            // Se lanza la excepción específica para conflicto ID vs Descripción
                            throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_TIPO_DOCUMENTO);
                        }

                        // Conflicto de Estado: Si se proveyó el estado Y no coincide.
                        if (estado.HasValue && tipoDocumentoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {tipoDocumentoId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{tipoDocumentoUnico.Estado}'.");
                            // Se lanza la excepción específica para conflicto ID vs Estado
                            throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_ID_Y_ESTADO_ASOCIADO_TIPO_DOCUMENTO);
                        }
                    }
                }

                // 3. CASO 2: Descripción en conflicto con el Estado (Solo si no se usó el ID).
                if (!tipoDocumentoId.HasValue && !string.IsNullOrEmpty(descripcion) && estado.HasValue)
                {
                    // Búsqueda solo por Descripción. Si encuentra algo, la Descripción es correcta.
                    var tipoDocumentoSoloDescripcion = await _iTipoDocumentoRepositorio.BuscarTipoDocumentoAsync(null, descripcion, null);

                    if (tipoDocumentoSoloDescripcion != null && tipoDocumentoSoloDescripcion.Any())
                    {
                        // La descripción es correcta. El conflicto es con el estado.
                        _logger.LogWarning($"La descripción del tipo de documento '{descripcion}' es correcta, pero no coincide con el estado {estado.Value}.");
                        // Se mantiene el mensaje correcto que ya tenías
                        throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_TIPO_DOCUMENTO);
                    }
                }

                // 4. FALLBACK: Si no se encontró nada en las búsquedas específicas (ni con filtros, ni en granular)
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_BUSQUEDA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el tipo de documento, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_BUSQUEDA);
            }
            catch (ExcepcionTipoDocumento)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el tipo de documento.");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_BUSQUEDA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarTipoDocumentoServicioAsync(TipoDocumentoEditarDto tipoDocumentoEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionTipoDocumentoNormalizada = NormalizarCampo(tipoDocumentoEditarDto.Descripcion);

            var tipoDocumentoExistente = await _iTipoDocumentoRepositorio.BuscarTipoDocumentoAsync(tipoDocumentoEditarDto.TipoDocumentoId);

            var tipoDocumentoUnico = tipoDocumentoExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (tipoDocumentoUnico == null)
            {
                _logger.LogWarning("No se encontró el tipo de documento con ID {TipoDocumentoId}.", tipoDocumentoEditarDto.TipoDocumentoId);
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_BUSQUEDA);
            }
            var tipoDocumento = new TipoDocumento
            {
                TipoDocumentoID = tipoDocumentoEditarDto.TipoDocumentoId,
                Descripcion = descripcionTipoDocumentoNormalizada,
                Estado = tipoDocumentoUnico.Estado
            };
            tipoDocumento.ValidacionesTipoDocumento();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando tipo de documento...");
                await _iTipoDocumentoRepositorio.EditarTipoDocumentoAsync(tipoDocumento);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el tipo de documento, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_EDICION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar el tipo de documento");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_EDICION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoTipoDocumentoServicioAsync(int idTipoDocumento, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del tipo de documento...");
                await _iTipoDocumentoRepositorio.CambiarEstadoTipoDocumentoAsync(idTipoDocumento, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                _logger.LogInformation($"Tipo de Documento cambiado con éxito. ID del rol: {idTipoDocumento}");
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar el estado del tipo de documento, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_ELIMINACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al cambiar el estado el tipo de documento");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_ELIMINACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<TipoDocumentoListarDto>> ListarTipoDocumentosPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var tiposDocumentos = await _iTipoDocumentoRepositorio.ListarTipoDocumentosPorEstadoAsync(estado);
                if (tiposDocumentos == null || tiposDocumentos.Count == 0)
                {
                    _logger.LogInformation("No se encontraron tipos de documentos por el estado.");
                    throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_VISUALIZACION);
                }
                var listaTipoDocumentosDto = tiposDocumentos.Select(c => new TipoDocumentoListarDto
                {
                    TipoDocumentoId = c.TipoDocumentoID,
                    Descripcion = c.Descripcion
                }).ToList();

                return listaTipoDocumentosDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar los tipos de documentos por estado, el error tiene relación con la base de datos.");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_VISUALIZACION);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar los tipos de documentos por el estado seleccionado");
                throw new ExcepcionTipoDocumento(ExcepcionTipoDocumento.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
