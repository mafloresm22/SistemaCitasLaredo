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
    public class GestionarMotivoConsulta(IMotivoConsultaRepositorio iMotivoConsultaRepositorio, IDataAccess iDataAccess, ILogger<GestionarMotivoConsulta> logger) : BaseService
    {
        private readonly IMotivoConsultaRepositorio _iMotivoConsultaRepositorio = iMotivoConsultaRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarMotivoConsulta> _logger = logger;

        public async Task<int> CrearMotivoConsultaServicioAsync(MotivoConsultaCrearDto motivoConsultaCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionMotivoConsultaNormalizada = NormalizarCampo(motivoConsultaCrearDto.Descripcion);


            var motivoConsultaExistente = await _iMotivoConsultaRepositorio.VerificarSiMotivoConsultaExistePorDescripcionAsync(motivoConsultaCrearDto.Descripcion);
            if (motivoConsultaExistente)
            {
                _logger.LogInformation("El motivo de consulta ya existe. La creacion finalizo");
                throw new ExcepcionMotivoConsulta($"{ExcepcionMotivoConsulta.ERROR_DE_DUPLICACION_DE_MOTIVO_CONSULTA}{motivoConsultaCrearDto.Descripcion}");
            }

            _logger.LogInformation("Creando motivo de consulta...");
            var motivoConsulta = new MotivoConsulta
            {
                Descripcion = descripcionMotivoConsultaNormalizada,
                Estado = (EstadoGeneral)motivoConsultaCrearDto.Estado
            };
            motivoConsulta.ValidacionesMotivoConsulta();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var idMotivoConsulta = await _iMotivoConsultaRepositorio.CrearMotivoConsultaAsync(motivoConsulta);
                await _iDataAccess.TerminarTransaccionAsync();
                return idMotivoConsulta;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear el motivo de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_CREACION_MOTIVO_CONSULTA, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear el motivo de consulta.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_CREACION_MOTIVO_CONSULTA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<MotivoConsultaBuscarDto>> BuscarMotivoConsultaServicioAsync(int? motivoConsultaId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando motivo de consulta con filtros...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros combinados
                // Se asume que el repositorio usa el operador LIKE para la descripción
                var motivos = await _iMotivoConsultaRepositorio.BuscarMotivoConsultaAsync(motivoConsultaId, descripcion, estado);

                if (motivos != null && motivos.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    var buscarMotivosDto = motivos.Select(c => new MotivoConsultaBuscarDto
                    {
                        MotivoConsultaId = c.MotivoConsultaID,
                        Descripcion = c.Descripcion,
                        Estado = (int)c.Estado
                    }).ToList();
                    return buscarMotivosDto;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: motivoConsultaId está presente. Verificamos si existe SÓLO por ID.
                if (motivoConsultaId.HasValue)
                {
                    // Búsqueda solo por ID.
                    var motivoSoloId = await _iMotivoConsultaRepositorio.BuscarMotivoConsultaAsync(motivoConsultaId);
                    var motivoUnico = motivoSoloId?.FirstOrDefault();

                    if (motivoUnico != null)
                    {
                        // Conflicto 2a: ID vs Descripción (si se usó LIKE en el SP, aquí revisamos si la descripción existe en la entidad)
                        // Usamos Contains para replicar el comportamiento de LIKE en el diagnóstico.
                        if (!string.IsNullOrEmpty(descripcion) && !motivoUnico.Descripcion.Contains(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {motivoConsultaId.Value} existe, pero la Descripción proporcionada '{descripcion}' no coincide con la real '{motivoUnico.Descripcion}'.");
                            throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_MOTIVO_CONSULTA);
                        }

                        // Conflicto 2b: ID vs Estado
                        if (estado.HasValue && motivoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {motivoConsultaId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{motivoUnico.Estado}'.");
                            throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_ID_Y_ESTADO_ASOCIADO_MOTIVO_CONSULTA);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado (el motivo encontrado)
                        var buscarMotivosDto = motivoSoloId.Select(c => new MotivoConsultaBuscarDto
                        {
                            MotivoConsultaId = c.MotivoConsultaID,
                            Descripcion = c.Descripcion,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarMotivosDto;
                    }
                }

                // 3. FALLBACK: Si no se encontró nada en las búsquedas
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_BUSQUEDA_MOTIVO_CONSULTA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el motivo de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_BUSQUEDA_MOTIVO_CONSULTA, sqlEx);
            }
            catch (ExcepcionMotivoConsulta)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el motivo de consulta.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_BUSQUEDA_MOTIVO_CONSULTA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarMotivoConsultaServicioAsync(MotivoConsultaEditarDto motivoConsultaEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionMotivoConsultaNormalizada = NormalizarCampo(motivoConsultaEditarDto.Descripcion);

            var motivoConsultaExistente = await _iMotivoConsultaRepositorio.BuscarMotivoConsultaAsync(motivoConsultaEditarDto.MotivoConsultaId);
            var motivoConsultaUnico = motivoConsultaExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();


            if (motivoConsultaUnico == null)
            {
                _logger.LogWarning("No se encontro el motivo consulta con el ID {MotivoConsultaId}", motivoConsultaEditarDto.MotivoConsultaId);
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_BUSQUEDA_MOTIVO_CONSULTA);
            }

            var motivoConsulta = new MotivoConsulta
            {
                MotivoConsultaID = motivoConsultaEditarDto.MotivoConsultaId,
                Descripcion = descripcionMotivoConsultaNormalizada,
                Estado = motivoConsultaUnico.Estado
            };
            motivoConsulta.ValidacionesMotivoConsulta();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando motivo de consulta...");
                await _iMotivoConsultaRepositorio.EditarMotivoConsultaAsync(motivoConsulta);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al editar el motivo de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_EDICION_MOTIVO_CONSULTA, SqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al editar el motivo de consulta.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_EDICION_MOTIVO_CONSULTA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarMotivoConsultaPorEstadoServicioAsync(int motivoConsultaId, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando motivo de consulta...");
                await _iMotivoConsultaRepositorio.CambiarEstadoMotivoConsultaAsync(motivoConsultaId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar el motivo de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_ELIMINACION_MOTIVO_CONSULTA, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al cambiar el motivo de consulta.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_ELIMINACION_MOTIVO_CONSULTA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<List<MotivoConsultaListarDto>> ListarMotivoConsultasPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Listando motivos de consulta ...");
                var motivosConsulta = await _iMotivoConsultaRepositorio.ListarMotivoConsultasPorEstadoAsync(estado);
                if (motivosConsulta == null || motivosConsulta.Count == 0)
                {
                    _logger.LogInformation("No se encontraron motivos de consulta.");
                    throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_VISUALIZACION_MOTIVO_CONSULTA);
                }
                var motivoConsultaListarDto = motivosConsulta.Select(c => new MotivoConsultaListarDto
                {
                    MotivoConsultaId = c.MotivoConsultaID,
                    Descripcion = c.Descripcion
                }).ToList();
                return motivoConsultaListarDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar los motivos de consulta, el error tiene relación con la base de datos.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_VISUALIZACION_MOTIVO_CONSULTA, SqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar los motivos de consulta.");
                throw new ExcepcionMotivoConsulta(ExcepcionMotivoConsulta.ERROR_DE_VISUALIZACION_MOTIVO_CONSULTA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
