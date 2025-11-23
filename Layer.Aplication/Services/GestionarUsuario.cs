using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Security;
using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;

namespace Layer.Aplication.Services
{
    public class GestionarUsuario(IUsuarioRepositorio iUsuarioRepositorio, IRolRepositorio iRolRepositorio, IDataAccess iDataAccess, ILogger<GestionarUsuario> logger)
    {
        private readonly IUsuarioRepositorio _iUsuarioRepositorio = iUsuarioRepositorio;
        private readonly IRolRepositorio _iRolRepositorio = iRolRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarUsuario> _logger = logger;



        public async Task<int> CrearUsuarioServicioAsync(UsuarioCrearDto usuarioCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            var usuarioExistente = await _iUsuarioRepositorio.VerificarSiUsuarioExistePorNombreAsync(usuarioCrearDto.UsuarioNombre);
            if (usuarioExistente)
            {
                _logger.LogInformation("El usuario ya existe. La creación se finalizo");
                throw new ExcepcionUsuario($"{ExcepcionUsuario.ERROR_DE_DUPLICACION_DE_USUARIO}{usuarioCrearDto.UsuarioNombre}");
            }

            _logger.LogInformation("Creando usuario...");
            SecurityHelper.CrearPasswordHash(usuarioCrearDto.Contrasena, out byte[] passwordHash, out byte[] passwordSalt);

            var usuario = new Usuario
            {
                Rol = new Rol { RolID = usuarioCrearDto.RolId },
                UsuarioNombre = usuarioCrearDto.UsuarioNombre,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Correo = usuarioCrearDto.Correo,
                FechaRegistro = usuarioCrearDto.FechaRegistro,
                Estado = (EstadoGeneral)usuarioCrearDto.Estado
            };
            usuario.ValidacionesUsuario();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var id = await _iUsuarioRepositorio.CrearUsuarioAsync(usuario);
                await _iDataAccess.TerminarTransaccionAsync();
                return id;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear el usuario, el error tiene relación con la base de datos.");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_CREACION_USUARIO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear el usuario");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_CREACION_USUARIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<UsuarioBuscarDto>> BuscarUsuariosServicioAsync(int? usuarioId = null, string? nombreUsuario = null, EstadoGeneral? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando usuarios con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros combinados
                var usuarios = await _iUsuarioRepositorio.BuscarUsuariosAsync(usuarioId, nombreUsuario, estado);

                if (usuarios != null && usuarios.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    var buscarUsuariosDto = usuarios.Select(c => new UsuarioBuscarDto
                    {
                        UsuarioId = c.UsuarioID,
                        UsuarioNombre = c.UsuarioNombre,
                        Rol = c.Rol.Descripcion,
                        Correo = c.Correo,
                        FechaRegistro = c.FechaRegistro,
                        Estado = (int)c.Estado
                    }).ToList();
                    return buscarUsuariosDto;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: UsuarioId está presente. Verificamos si existe SÓLO por ID.
                if (usuarioId.HasValue)
                {
                    // Búsqueda solo por ID.
                    var usuarioSoloId = await _iUsuarioRepositorio.BuscarUsuariosAsync(usuarioId, null, null);
                    var usuarioUnico = usuarioSoloId?.FirstOrDefault();

                    if (usuarioUnico != null)
                    {
                        // Conflicto 2a: ID vs NombreUsuario
                        if (!string.IsNullOrEmpty(nombreUsuario) && !usuarioUnico.UsuarioNombre.Equals(nombreUsuario, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {usuarioId.Value} existe, pero el Nombre de Usuario proporcionado '{nombreUsuario}' no coincide con el real '{usuarioUnico.UsuarioNombre}'.");
                            throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_USUARIO);
                        }

                        // Conflicto 2b: ID vs Estado
                        if (estado.HasValue && usuarioUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {usuarioId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{usuarioUnico.Estado}'.");
                            throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_ID_Y_ESTADO_ASOCIADO_USUARIO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado
                        var buscarUsuariosDto = usuarioSoloId.Select(c => new UsuarioBuscarDto
                        {
                            UsuarioId = c.UsuarioID,
                            UsuarioNombre = c.UsuarioNombre,
                            Rol = c.Rol.Descripcion,
                            Correo = c.Correo,
                            FechaRegistro = c.FechaRegistro,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarUsuariosDto;
                    }
                }

                // 3. CASO 2: UsuarioId NO está presente, pero NombreUsuario SÍ está presente.
                if (!usuarioId.HasValue && !string.IsNullOrEmpty(nombreUsuario))
                {
                    // Búsqueda solo por Nombre de Usuario.
                    var usuarioSoloNombre = await _iUsuarioRepositorio.BuscarUsuariosAsync(null, nombreUsuario, null);
                    var usuariosPorNombre = usuarioSoloNombre;

                    if (usuariosPorNombre != null && usuariosPorNombre.Any())
                    {
                        // Si hay filtro de estado adicional, lo aplicamos en memoria para ver si hay coincidencias.
                        if (estado.HasValue)
                        {
                            var usuariosFiltrados = usuariosPorNombre
                                .Where(u => u.Estado == estado.Value);

                            if (usuariosFiltrados.Any())
                            {
                                var buscarUsuariosDto = usuariosFiltrados.Select(c => new UsuarioBuscarDto
                                {
                                    UsuarioId = c.UsuarioID,
                                    UsuarioNombre = c.UsuarioNombre,
                                    Rol = c.Rol.Descripcion,
                                    Correo = c.Correo,
                                    FechaRegistro = c.FechaRegistro,
                                    Estado = (int)c.Estado
                                }).ToList();
                                return buscarUsuariosDto;
                            }
                            else
                            {
                                // Se encontró por Nombre de Usuario, pero el estado no coincidió.
                                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_ID_Y_ESTADO_ASOCIADO_USUARIO);
                            }
                        }

                        // Si solo se usó NombreUsuario, retornamos todos los encontrados.
                        var buscarUsuariosDtoFinal = usuariosPorNombre.Select(c => new UsuarioBuscarDto
                        {
                            UsuarioId = c.UsuarioID,
                            UsuarioNombre = c.UsuarioNombre,
                            Rol = c.Rol.Descripcion,
                            Correo = c.Correo,
                            FechaRegistro = c.FechaRegistro,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarUsuariosDtoFinal;
                    }
                }

                // 4. FALLBACK: Si no se encontró nada en las búsquedas
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el usuario, el error tiene relación con la base de datos.");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO, sqlEx);
            }
            catch (ExcepcionUsuario)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el usuario.");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarUsuarioServicioAsync(UsuarioEditarDto usuarioEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            var usuarioExistente = await _iUsuarioRepositorio.BuscarUsuariosAsync(usuarioEditarDto.UsuarioId);
            var usuarioUnico = usuarioExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (usuarioUnico == null)
            {
                _logger.LogWarning("El usuario con ID {UsuarioId} no existe.", usuarioEditarDto.UsuarioId);
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO);
            }

            byte[] passwordHash = usuarioUnico.PasswordHash;
            byte[] passwordSalt = usuarioUnico.PasswordSalt;
            if (!string.IsNullOrWhiteSpace(usuarioEditarDto.Contrasena))
            {
                SecurityHelper.CrearPasswordHash(usuarioEditarDto.Contrasena, out passwordHash, out passwordSalt);
            }
            var usuario = new Usuario
            {
                UsuarioID = usuarioEditarDto.UsuarioId,
                Rol = new Rol { RolID = usuarioEditarDto.RolID },
                UsuarioNombre = usuarioEditarDto.UsuarioNombre,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Correo = usuarioEditarDto.Correo,
                Estado = usuarioUnico.Estado
            };
            usuario.ValidacionesUsuario();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando usuario...");
                await _iUsuarioRepositorio.EditarUsuarioAsync(usuario);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el usuario, el error tiene relación con la base de datos.");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_EDICION_USUARIO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar el usuario");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_EDICION_USUARIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoUsuarioServicioAsync(int usuarioId, EstadoGeneral estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del usuario...");
                await _iUsuarioRepositorio.CambiarEstadoUsuarioAsync(usuarioId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar el estado del usuario, el error tiene relación con la base de datos.");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_ELIMINACION_USUARIO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al cambiar el estado del usuario");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_ELIMINACION_USUARIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<UsuarioListarDto>> ListarUsuariosPorEstadoServicioAsync(EstadoGeneral estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Listando usuarios por estado...");
                var usuarios = await _iUsuarioRepositorio.ListarUsuariosPorEstadoAsync(estado);
                if (usuarios == null || usuarios.Count == 0)
                {
                    _logger.LogInformation("No se encontraron usuarios por el estado elegido.");
                    throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_VISUALIZACION_USUARIO);
                }
                var listaUsuarioDto = usuarios.Select(c => new UsuarioListarDto
                {
                    UsuarioId = c.UsuarioID,
                    UsuarioNombre = c.UsuarioNombre,
                    Rol = c.Rol.Descripcion,
                    Correo = c.Correo,
                    FechaRegistro = c.FechaRegistro
                }).ToList();
                return listaUsuarioDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar los usuarios, el error tiene relación con la base de datos.");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_VISUALIZACION_USUARIO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar los usuarios");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_VISUALIZACION_USUARIO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // Se requiere una clase o método estático para la criptografía, ej: SecurityHelper.VerificarContrasena
        // Aquí solo se muestra la lógica del servicio.

        public async Task<UsuarioAutenticadoDto> LoginServicioAsync(UsuarioLoginDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                // 1. OBTENER DATOS (Hash y Salt)
                var usuario = await _iUsuarioRepositorio.ObtenerUsuarioParaLoginAsync(dto.UsuarioNombre);

                if (usuario == null)
                {
                    // Error genérico por seguridad: no revelar si existe el usuario o la contraseña es incorrecta.
                    throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO);
                }

                // 2. VERIFICAR CONTRASEÑA
                // Lógica de seguridad CLAVE: Se verifica el hash en la aplicación.
                bool passwordValida = SecurityHelper.VerificarContrasena( // Asumimos esta utilidad
                    dto.Password,
                    usuario.PasswordHash,
                    usuario.PasswordSalt
                );

                if (!passwordValida)
                {
                    throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_CREDENCIALES_INVALIDA);
                }

                if (usuario.Estado != EstadoGeneral.Activo)
                {
                    throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_USUARIO_INACTIVO);
                }

                // 4. MAPEO EXITOSO
                // Aquí se puede incluir la lógica para buscar la descripción del Rol
                var rol = (await _iRolRepositorio.BuscarRolAsync(usuario.Rol.RolID))?.FirstOrDefault();

                return new UsuarioAutenticadoDto
                {
                    UsuarioId = usuario.UsuarioID,
                    UsuarioNombre = usuario.UsuarioNombre,
                    PasswordHash = usuario.PasswordHash,
                    PasswordSalt = usuario.PasswordSalt,
                    RolId = usuario.Rol.RolID,
                    RolDescripcion = rol?.Descripcion ?? "Desconocido",
                    Estado = (int)usuario.Estado
                };
            }
            catch (ExcepcionUsuario)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico durante el login.");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<UsuarioAutenticadoPacienteDto> LoginPacienteServicioAsync(UsuarioLoginDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                // 1. OBTENER DATOS (Hash y Salt)
                var usuario = await _iUsuarioRepositorio.ObtenerUsuarioPacienteParaLoginAsync(dto.UsuarioNombre);
                //var usuario = await _iUsuarioRepositorio.ObtenerUsuarioParaLoginAsync(dto.UsuarioNombre);


                if (usuario == null)
                {
                    // Error genérico por seguridad: no revelar si existe el usuario o la contraseña es incorrecta.
                    throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO);
                }

                // 2. VERIFICAR CONTRASEÑA
                // Lógica de seguridad CLAVE: Se verifica el hash en la aplicación.
                bool passwordValida = SecurityHelper.VerificarContrasena( // Asumimos esta utilidad
                    dto.Password,
                    usuario.Usuario.PasswordHash,
                    usuario.Usuario.PasswordSalt
                );

                if (!passwordValida)
                {
                    throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_CREDENCIALES_INVALIDA);
                }

                if (usuario.Usuario.Estado != EstadoGeneral.Activo)
                {
                    throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_USUARIO_INACTIVO);
                }

                // 4. MAPEO EXITOSO
                // Aquí se puede incluir la lógica para buscar la descripción del Rol

                return new UsuarioAutenticadoPacienteDto
                {
                    UsuarioId = usuario.Usuario.UsuarioID,
                    PacienteId = usuario.PacienteID,
                };
            }
            catch (ExcepcionUsuario)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico durante el login.");
                throw new ExcepcionUsuario(ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
