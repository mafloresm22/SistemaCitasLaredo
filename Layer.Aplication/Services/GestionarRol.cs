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
    public class GestionarRol(IRolRepositorio iRolRepositorio, IDataAccess iDataAccess, ILogger<GestionarRol> logger) : BaseService
    {
        private readonly IRolRepositorio _iRolRepositorio = iRolRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarRol> _logger = logger;

        public async Task<int> CrearRolServicioAsync(RolCrearDto rolCrearDto)
        {
            // 1. ABRIR CONEXIÓN antes de la primera operación de BD (Verificación)
            await _iDataAccess.AbrirConexionAsync(); //
            string descripcionRolNormalizada = NormalizarCampo(rolCrearDto.Descripcion);

            try // Contenedor principal para CerrarConexionAsync
            {
                var rolExistente = await _iRolRepositorio.VerificarSiRolExistePorDescripcionAsync(rolCrearDto.Descripcion);
                if (rolExistente)
                {
                    _logger.LogInformation("El rol ya existe. La creación se finalizo");
                    // Se lanza la excepción. El bloque finally se encargará de cerrar la conexión.
                    throw new ExcepcionRol($"{ExcepcionRol.ERROR_DE_DUPLICACION_DE_ROL}{rolCrearDto.Descripcion}");
                }

                _logger.LogInformation("Creando rol...");
                var rol = new Rol
                {
                    Descripcion = descripcionRolNormalizada,
                    Estado = (EstadoGeneral)rolCrearDto.Estado
                };
                rol.ValidacionesRol();

                try
                {
                    await _iDataAccess.IniciarTransaccionAsync();
                    var idRol = await _iRolRepositorio.CrearRolAsync(rol);
                    await _iDataAccess.TerminarTransaccionAsync();
                    return idRol;
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627) 
                {
                    _logger.LogError(sqlEx, "Intento de creación de rol duplicado. Valor: {Valor}", rolCrearDto.Descripcion);
                    // Lanza una excepción de negocio específica
                    throw new ExcepcionRol(ExcepcionRol.ERROR_DE_DUPLICACION_DE_ROL, sqlEx);
                }
                catch (SqlException SqlEx)
                {
                    await _iDataAccess.CancelarTransaccionAsync();
                    _logger.LogError(SqlEx, "Error al crear el rol, el error tiene relación con la base de datos.");
                    throw new ExcepcionRol(ExcepcionRol.ERROR_DE_CREACION);
                }
                catch (Exception ex)
                {
                    await _iDataAccess.CancelarTransaccionAsync();
                    _logger.LogError(ex, "Error general al crear el rol");
                    throw new ExcepcionRol(ExcepcionRol.ERROR_DE_CREACION);
                }
            }
            finally
            {
                // 4. Se asegura el cierre de la conexión, especialmente si el flujo salió por una excepción
                // antes de iniciar la transacción (p. ej., la verificación de duplicidad).
                await _iDataAccess.CerrarConexionAsync(); //
            }
        }

        public async Task<IEnumerable<Rol>> BuscarRolAsync(int? rolId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando rol con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros
                var roles = await _iRolRepositorio.BuscarRolAsync(rolId, descripcion, estado);

                if (roles != null && roles.Any())
                {
                    return roles;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: ID en conflicto con otros campos.
                if (rolId.HasValue)
                {
                    //Buscamos el rol SOLAMENTE por ID  para verificar su existencia y obtener sus datos reales.
                    var rolesSoloId = await _iRolRepositorio.BuscarRolAsync(rolId, null, null);
                    var rolUnico = rolesSoloId?.FirstOrDefault();

                    if (rolUnico != null)
                    {
                        // El ID es válido. Ahora, verificamos el conflicto con los demás filtros.
                        // Conflicto de DESCRIPCION: Si se proveyó la descricpion y no coincide.
                        if (!string.IsNullOrEmpty(descripcion) && !rolUnico.Descripcion.Equals(descripcion, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {rolId.Value} existe, pero la descripción proporcionada '{descripcion}' no coincide con la real '{rolUnico.Descripcion}'.");
                            // Se lanza la excepción específica para conflicto ID vs Descripción
                            throw new ExcepcionRol(ExcepcionRol.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_ROL);
                        }

                        // Conflicto de Estado: Si se proveyó el estado Y no coincide.
                        if (estado.HasValue && rolUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {rolId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{rolUnico.Estado}'.");
                            // Se lanza la excepción específica para conflicto ID vs Estado
                            throw new ExcepcionRol(ExcepcionRol.ERROR_DE_ID_Y_ESTADO_ASOCIADO_ROL);
                        }
                    }
                }

                // 3. CASO 2: Descripción en conflicto con el Estado (Solo si no se usó el ID).
                if (!rolId.HasValue && !string.IsNullOrEmpty(descripcion) && estado.HasValue)
                {
                    // Búsqueda solo por Descripción. Si encuentra algo, la Descripción es correcta.
                    var rolSoloDescripcion = await _iRolRepositorio.BuscarRolAsync(null, descripcion, null);

                    if (rolSoloDescripcion != null && rolSoloDescripcion.Any())
                    {
                        // La descripción es correcta. El conflicto es con el estado.
                        _logger.LogWarning($"La descripción del rol '{descripcion}' es correcta, pero no coincide con el estado {estado.Value}.");
                        // Se mantiene el mensaje correcto que ya tenías
                        throw new ExcepcionRol(ExcepcionRol.ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_ROL);
                    }
                }

                // 4. FALLBACK: Si no se encontró nada en las búsquedas específicas (ni con filtros, ni en granular)
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_BUSQUEDA);

            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el rol, el error tiene relación con la base de datos.");
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_BUSQUEDA);
            }
            catch (ExcepcionRol)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el rol.");
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_BUSQUEDA);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarRolServicioAsync(RolEditarDto rolEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string descripcionRolNormalizada = NormalizarCampo(rolEditarDto.Descripcion);

            var rolExistente = await _iRolRepositorio.BuscarRolAsync(rolEditarDto.RolId);

            var rolUnico = rolExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (rolUnico == null)
            {
                _logger.LogWarning("No se encontró el Rol con ID {RolID}", rolEditarDto.RolId);
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_BUSQUEDA);
            }

            var rol = new Rol
            {
                RolID = rolEditarDto.RolId,
                Descripcion = descripcionRolNormalizada,
                Estado = rolUnico.Estado
            };
            rol.ValidacionesRol();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando Rol...");
                await _iRolRepositorio.EditarRolAsync(rol);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el rol, el error tiene relación con la base de datos.");
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_EDICION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar el rol");
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_EDICION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoRolServicioAsync(int rolId, EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del rol a {Estado}...", estado);

                await _iRolRepositorio.CambiarEstadoRolAsync(rolId, estado);

                await _iDataAccess.TerminarTransaccionAsync();
                _logger.LogInformation($"Estado del rol cambiado con éxito. ID del rol: {rolId}");
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar el estado del rol, el error tiene relación con la base de datos.");
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_ELIMINACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al cambiar estado del rol");
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_ELIMINACION);
            }
        }

        public async Task<List<RolListarDto>> ListarRolesPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();

                var roles = await _iRolRepositorio.ListarRolesPorEstadoAsync(estado);

                if (roles == null || roles.Count == 0)
                {
                    _logger.LogInformation("No se encontraron roles por el estado elegido.");
                    throw new ExcepcionRol(ExcepcionRol.ERROR_DE_VISUALIZACION);
                }
                var listaRolesDto = roles.Select(c => new RolListarDto
                {
                    RolId = c.RolID,
                    Descripcion = c.Descripcion
                }).ToList();
                return listaRolesDto;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al listar los roles, el error tiene relación con la base de datos.");
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_VISUALIZACION);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar los roles.");
                throw new ExcepcionRol(ExcepcionRol.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}