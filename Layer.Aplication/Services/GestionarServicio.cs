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
    public class GestionarServicio (IServicioRepositorio iServicioRepositorio, IDataAccess iDataAccess, ILogger <GestionarServicio> logger) : BaseService
    {
        private readonly IServicioRepositorio _iServicioRepositorio = iServicioRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarServicio> _logger = logger;

        public async Task<int> CrearServicioServicioAsync(ServicioCrearDto servicioCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionServicio = NormalizarCampo(servicioCrearDto.Descripcion);

            try
            {
                var servicioExistente = await _iServicioRepositorio.VerificarServicioExistenteAsync(descripcionServicio);
                if (servicioExistente)
                {
                    _logger.LogInformation("El servicio ya existe. La creación se finalizo");
                    throw new ExcepcionServicio(ExcepcionServicio.ERROR_DESCRIPCION_DUPLICADA);
                }
                var servicio = new Servicio
                {
                    Grupo = new Grupo { GrupoID = servicioCrearDto.ServicioGrupoID },
                    Descripcion = descripcionServicio,
                    Estado = (EstadoGeneral)servicioCrearDto.Estado
                };
                servicio.ValidacionesServicio();

                try
                {
                    await _iDataAccess.IniciarTransaccionAsync();
                    var idServicioCreado = await _iServicioRepositorio.CrearServicioAsync(servicio);
                    await _iDataAccess.TerminarTransaccionAsync();
                    return idServicioCreado;
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627)
                {
                    await _iDataAccess.CancelarTransaccionAsync();
                    _logger.LogError(sqlEx, "Error de SQL al crear el servicio: {Mensaje}", sqlEx.Message);
                    throw new ExcepcionServicio(ExcepcionServicio.ERROR_CREACION, sqlEx);
                }
                catch (SqlException sqlEx)
                {
                    await _iDataAccess.CancelarTransaccionAsync();
                    _logger.LogError(sqlEx, "Error de SQL al crear el servicio: {Mensaje}", sqlEx.Message);
                    throw new ExcepcionServicio(ExcepcionServicio.ERROR_CREACION, sqlEx);
                }
                catch (Exception ex)
                {
                    await _iDataAccess.CancelarTransaccionAsync();
                    _logger.LogError(ex, "Error al crear el servicio: {Mensaje}", ex.Message);
                    throw new ExcepcionServicio(ExcepcionServicio.ERROR_CREACION, ex);
                }
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<IEnumerable<Servicio>> BuscarServiciosServicioAsync(Servicio servicio)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                if (string.IsNullOrWhiteSpace(servicio.Descripcion))
                    servicio.Descripcion = null;

                if (servicio.ServicioID == 0)
                    servicio.ServicioID = null;

                if (servicio.Grupo == null)
                    servicio.Grupo = new Grupo();

                if (servicio.Grupo.GrupoID == 0)
                    servicio.Grupo.GrupoID = default;

                if (!servicio.Estado.HasValue || !Enum.IsDefined(typeof(EstadoGeneral), servicio.Estado.Value) || servicio.Estado.Value == 0)
                    servicio.Estado = null;


                var servicios = await _iServicioRepositorio.BuscarServiciosAsync(servicio);

                if (servicios != null && servicios.Any())
                    return servicios;

                int? servicioID = servicio.ServicioID;
                string? descripcion = servicio.Descripcion;
                EstadoGeneral? estado = servicio.Estado;

                if (servicioID.HasValue)
                {
                    var soloIdFiltro = new Servicio { ServicioID = servicioID };
                    var soloId = await _iServicioRepositorio.BuscarServiciosAsync(soloIdFiltro);
                    var unico = soloId?.FirstOrDefault();

                    if (unico != null)
                    {
                        if (!string.IsNullOrEmpty(descripcion) &&
                            !unico.Descripcion.Equals(descripcion, StringComparison.OrdinalIgnoreCase))
                            throw new ExcepcionServicio(ExcepcionServicio.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_SERVICIO);

                        if (estado.HasValue && unico.Estado != estado.Value)
                            throw new ExcepcionServicio(ExcepcionServicio.ERROR_DE_ID_Y_ESTADO_ASOCIADO_SERVICIO);
                    }
                }

                if (!servicioID.HasValue && !string.IsNullOrEmpty(descripcion) && estado.HasValue)
                {
                    var soloDesc = await _iServicioRepositorio.BuscarServiciosAsync(
                        new Servicio { Descripcion = descripcion }
                    );

                    if (soloDesc.Any())
                        throw new ExcepcionServicio(ExcepcionServicio.ERROR_VISUALIZACION);
                }

                throw new ExcepcionServicio(ExcepcionServicio.ERROR_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<bool> EditarServicioServicioAsync(ServicioEditarDto servicioEditarDto)
        {
            var filtroBusqueda = new Servicio { ServicioID = servicioEditarDto.ServicioID };

            string descripcionServicio = NormalizarCampo(servicioEditarDto.Descripcion);
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                var servicioExistente = await _iServicioRepositorio.BuscarServiciosAsync(filtroBusqueda);
                var servicioUnico = servicioExistente?.FirstOrDefault();

                if (servicioUnico == null)
                {
                    _logger.LogWarning("No se encontró el servicio con ID {ServicioID} para editar.", servicioEditarDto.ServicioID);
                    throw new ExcepcionServicio(ExcepcionServicio.ERROR_ID_NO_ENCONTRADO);
                }
                var servicioAEditar = new Servicio
                {
                    ServicioID = servicioEditarDto.ServicioID,
                    Grupo = new Grupo { GrupoID = servicioEditarDto.ServicioGrupoID },
                    Descripcion = descripcionServicio,
                    Estado = servicioUnico.Estado // Mantenemos el estado original
                };

                servicioAEditar.ValidacionesServicio(); // Validación de dominio
                await _iDataAccess.IniciarTransaccionAsync();
                await _iServicioRepositorio.EditarServicioAsync(servicioAEditar);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();

                if (SqlEx.Number == 2627)
                {
                    _logger.LogError(SqlEx, "Error de unicidad (2627) al editar servicio.");
                    throw new ExcepcionServicio(ExcepcionServicio.ERROR_DESCRIPCION_DUPLICADA, SqlEx);
                }

                _logger.LogError(SqlEx, "Error SQL al editar el servicio.");
                throw new ExcepcionServicio(ExcepcionServicio.ERROR_EDICION, SqlEx);
            }
            catch (ExcepcionServicio)
            {
                // Capturamos ExcepcionServicio (ID no encontrado, duplicidad, etc.) y la relanzamos.
                // Si hay una transacción pendiente, se debe cancelar antes de relanzar.
                await _iDataAccess.CancelarTransaccionAsync();
                throw;
            }
            catch (Exception ex)
            {
                // Rollback para errores generales (ej. de mapeo o lógica)
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar el servicio.");
                throw new ExcepcionServicio(ExcepcionServicio.ERROR_EDICION, ex);
            }
            finally
            {
                // 5. CERRAR CONEXIÓN al final de la ejecución, fuera de los bloques catch
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<bool> CambiarEstadoServicioServicioAsync(int servicioID, EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del rol a {Estado}...", estado);

                await _iServicioRepositorio.CambiarEstadoServicioAsync(servicioID, estado);

                await _iDataAccess.TerminarTransaccionAsync();
                _logger.LogInformation($"Estado del servicio cambiado con éxito. ID del rol: {servicioID}");
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar el estado del servicio, el error tiene relación con la base de datos.");
                throw new ExcepcionServicio(ExcepcionServicio.ERROR_DE_ELIMINACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al cambiar estado del servicio");
                throw new ExcepcionServicio(ExcepcionServicio.ERROR_DE_ELIMINACION);
            }
        }
    }
}
