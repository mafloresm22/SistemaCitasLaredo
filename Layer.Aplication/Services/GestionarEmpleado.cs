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
    public class GestionarEmpleado(IEmpleadoRepositorio iEmpleadoRepositorio, IUsuarioRepositorio iUsuarioRepositorio, IDataAccess iDataAccess, ILogger<GestionarEmpleado> logger) : BaseService
    {
        private readonly IEmpleadoRepositorio _iEmpleadoRepositorio = iEmpleadoRepositorio;
        private readonly IUsuarioRepositorio _iUsuarioRepositorio = iUsuarioRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarEmpleado> _logger = logger;

        public async Task<int> CrearEmpleadoServicioAsync(EmpleadoCrearDto empleadoCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string paternoEmpleadoNormalizada = NormalizarCampo(empleadoCrearDto.Paterno);
            string maternoEmpleadoNormalizada = NormalizarCampo(empleadoCrearDto.Materno);
            string nombresEmpleadoNormalizada = NormalizarCampo(empleadoCrearDto.Nombres);

            // 1. Verificación de duplicidad (Número de Documento)
            var empleadoExiste = await _iEmpleadoRepositorio.VerificarSiEmpleadoExistePorNumeroDocumentoAsync(empleadoCrearDto.NumeroDocumento);
            if (empleadoExiste)
            {
                _logger.LogInformation("El empleado ya existe. La creación se finalizo");
                throw new ExcepcionEmpleado($"{ExcepcionEmpleado.ERROR_DE_DUPLICACION_DE_EMPLEADO}{empleadoCrearDto.NumeroDocumento}");
            }

            // 2. Generación de Nombre de Usuario Único (Nombres[0] + Paterno + Materno[0])
            string nombreParte = empleadoCrearDto.Nombres.Substring(0, 1);
            string maternoParte = empleadoCrearDto.Materno.Substring(0, 1);

            string baseUsername = (nombreParte + empleadoCrearDto.Paterno + maternoParte)
                                    .ToLowerInvariant()
                                    .Replace(" ", "");

            string finalUsername = baseUsername;
            int counter = 0;

            // Bucle para verificar la unicidad en la BD (ej: dsanchezbr, dsanchezbr1, ...)
            while (await _iUsuarioRepositorio.VerificarSiUsuarioExistePorNombreAsync(finalUsername))
            {
                counter++;
                finalUsername = baseUsername + counter;
            }

            // 3. Generación de Hash y Salt Seguros
            SecurityHelper.CrearPasswordHash(empleadoCrearDto.Contrasena, out byte[] passwordHash, out byte[] passwordSalt);

            // 4. Creación y Validación de la Entidad USUARIO
            var usuario = new Usuario
            {
                Rol = new Rol { RolID = 3 }, // Asumimos 3 es el ID de Rol para Empleado
                UsuarioNombre = finalUsername,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Correo = empleadoCrearDto.Correo,
                FechaRegistro = empleadoCrearDto.FechaRegistro,
                Estado = EstadoGeneral.Activo // Estado general activo (31)
            };
            usuario.ValidacionesUsuario();

            _logger.LogInformation("Creando empleado...");
            // 5. Creación de la Entidad EMPLEADO (sin el ID de Usuario aún)
            var empleado = new Empleado
            {
                Usuario = usuario, // Se usa la referencia para mantener el grafo
                TipoDocumento = new TipoDocumento { TipoDocumentoID = empleadoCrearDto.TipoDocumentoID },
                Cargo = new Cargo { CargoID = empleadoCrearDto.CargoID },
                Paterno = paternoEmpleadoNormalizada,
                Materno = maternoEmpleadoNormalizada,
                Nombres = nombresEmpleadoNormalizada,
                FechaNacimiento = empleadoCrearDto.FechaNacimiento,
                NumeroDocumento = empleadoCrearDto.NumeroDocumento,
                Sexo = empleadoCrearDto.Sexo,
                Telefono = empleadoCrearDto.Telefono,
                FechaRegistro = empleadoCrearDto.FechaRegistro,
                Estado = (EstadoEmpleado)empleadoCrearDto.Estado
            };

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();

                // 6a. PERSISTIR USUARIO y obtener su ID
                var usuarioId = await _iUsuarioRepositorio.CrearUsuarioAsync(usuario);

                // 6b. ASIGNAR EL ID DE USUARIO (clave foránea) al Empleado
                empleado.Usuario.UsuarioID = usuarioId;

                // 6c. VALIDAR EMPLEADO AHORA CON EL ID DE USUARIO VÁLIDO (CRÍTICO)
                empleado.ValidarEmpleado();

                // 6d. PERSISTIR EMPLEADO
                var id = await _iEmpleadoRepositorio.CrearEmpleadoAsync(empleado);
                await _iDataAccess.TerminarTransaccionAsync();
                return id;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error SQL al crear el empleado y usuario: {Message}", SqlEx.Message);
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_CREACION_EMPLEADO, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear el empleado y usuario: {Message}", ex.Message);
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_CREACION_EMPLEADO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<EmpleadoBuscarDto>> BuscarEmpleadoServicioAsync(int? empleadoId = null, string? numeroDocumento = null, int? empleadoCargoId = null, EstadoEmpleado? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando empleado con filtros completos...");

                var empleados = await _iEmpleadoRepositorio.BuscarEmpleadoAsync(empleadoId, numeroDocumento, empleadoCargoId, estado);

                if (empleados != null && empleados.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    var buscarEmpleadosDto = empleados.Select(c => new EmpleadoBuscarDto
                    {
                        EmpleadoID = c.EmpleadoID,
                        UsuarioID = c.Usuario.UsuarioID,
                        Paterno = c.Paterno,
                        Materno = c.Materno,
                        Nombres = c.Nombres,
                        TipoDocumento = c.TipoDocumento.Descripcion,
                        NumeroDocumento = c.NumeroDocumento,
                        Sexo = c.Sexo,
                        Telefono = c.Telefono,
                        Cargo = c.Cargo.Descripcion,
                        FechaNacimiento = c.FechaNacimiento,
                        Estado = (int)c.Estado
                    }).ToList();
                    return buscarEmpleadosDto;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: EmpleadoId está presente. Verificamos si existe SÓLO por ID.
                if (empleadoId.HasValue)
                {
                    // Búsqueda solo por ID. Los otros filtros son NULL.
                    var empleadoSoloId = await _iEmpleadoRepositorio.BuscarEmpleadoAsync(empleadoId, null, null, null);
                    var empleadoUnico = empleadoSoloId?.FirstOrDefault();

                    if (empleadoUnico != null)
                    {
                        // Conflicto 2a: ID vs Número de Documento
                        if (!string.IsNullOrEmpty(numeroDocumento) && !empleadoUnico.NumeroDocumento.Equals(numeroDocumento, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {empleadoId.Value} existe, pero el Número de Documento proporcionado '{numeroDocumento}' no coincide.");
                            throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_EMPLEADO);
                        }

                        // Conflicto 2b: ID vs Cargo
                        if (empleadoCargoId.HasValue && empleadoUnico.Cargo.CargoID != empleadoCargoId.Value)
                        {
                            _logger.LogWarning($"El ID {empleadoId.Value} existe, pero el Cargo proporcionado '{empleadoCargoId.Value}' no coincide con el real '{empleadoUnico.Cargo.CargoID}'.");
                            throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_EMPLEADO);
                        }

                        // Conflicto 2c: ID vs Estado
                        if (estado.HasValue && empleadoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {empleadoId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{empleadoUnico.Estado}'.");
                            throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_ID_Y_ESTADO_ASOCIADO_EMPLEADO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado (el paciente soloId)
                        var buscarEmpleadosDto = empleadoSoloId.Select(c => new EmpleadoBuscarDto
                        {
                            EmpleadoID = c.EmpleadoID,
                            UsuarioID = c.Usuario.UsuarioID,
                            Paterno = c.Paterno,
                            Materno = c.Materno,
                            Nombres = c.Nombres,
                            TipoDocumento = c.TipoDocumento.Descripcion,
                            NumeroDocumento = c.NumeroDocumento,
                            Sexo = c.Sexo,
                            Telefono = c.Telefono,
                            Cargo = c.Cargo.Descripcion,
                            FechaNacimiento = c.FechaNacimiento,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarEmpleadosDto;
                    }
                }

                // 3. CASO 2: EmpleadoId NO está presente, pero NumeroDocumento SÍ está presente.
                if (!empleadoId.HasValue && !string.IsNullOrEmpty(numeroDocumento))
                {
                    // Búsqueda solo por Número de Documento.
                    var empleadoSoloDocumento = await _iEmpleadoRepositorio.BuscarEmpleadoAsync(null, numeroDocumento, null, null);
                    var empleadoUnico = empleadoSoloDocumento?.FirstOrDefault();

                    if (empleadoUnico != null)
                    {
                        // Conflicto 3a: NumeroDocumento vs Cargo
                        if (empleadoCargoId.HasValue && empleadoUnico.Cargo.CargoID != empleadoCargoId.Value)
                        {
                            _logger.LogWarning($"El Número de Documento '{numeroDocumento}' existe, pero el Cargo proporcionado '{empleadoCargoId.Value}' no coincide con el real '{empleadoUnico.Cargo.CargoID}'.");
                            throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_EMPLEADO);
                        }

                        // Conflicto 3b: NumeroDocumento vs Estado
                        if (estado.HasValue && empleadoUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El número de documento '{numeroDocumento}' es correcto, pero no coincide con el estado {estado.Value}.");
                            throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_ID_Y_ESTADO_ASOCIADO_EMPLEADO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado
                        var buscarEmpleadosDto = empleadoSoloDocumento.Select(c => new EmpleadoBuscarDto
                        {
                            EmpleadoID = c.EmpleadoID,
                            UsuarioID = c.Usuario.UsuarioID,
                            Paterno = c.Paterno,
                            Materno = c.Materno,
                            Nombres = c.Nombres,
                            TipoDocumento = c.TipoDocumento.Descripcion,
                            NumeroDocumento = c.NumeroDocumento,
                            Sexo = c.Sexo,
                            Telefono = c.Telefono,
                            Cargo = c.Cargo.Descripcion,
                            FechaNacimiento = c.FechaNacimiento,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarEmpleadosDto;
                    }
                }

                // 4. CASO 3: Solo se usa EmpleadoCargoId (y no se usó EmpleadoId ni NumeroDocumento).
                if (!empleadoId.HasValue && string.IsNullOrEmpty(numeroDocumento) && empleadoCargoId.HasValue)
                {
                    // Búsqueda solo por Cargo.
                    var empleadoSoloCargo = await _iEmpleadoRepositorio.BuscarEmpleadoAsync(null, null, empleadoCargoId, null);
                    var empleadoUnico = empleadoSoloCargo?.FirstOrDefault();

                    if (empleadoUnico != null)
                    {
                        if (estado.HasValue && empleadoUnico.Estado != estado.Value)
                        {
                            // Conflicto: Cargo vs Estado
                            _logger.LogWarning($"El cargo '{empleadoCargoId.Value}' es correcto, pero no coincide con el estado {estado.Value}.");
                            throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_ID_Y_ESTADO_ASOCIADO_EMPLEADO);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado.
                        var buscarEmpleadosDto = empleadoSoloCargo.Select(c => new EmpleadoBuscarDto
                        {
                            EmpleadoID = c.EmpleadoID,
                            UsuarioID = c.Usuario.UsuarioID,
                            Paterno = c.Paterno,
                            Materno = c.Materno,
                            Nombres = c.Nombres,
                            TipoDocumento = c.TipoDocumento.Descripcion,
                            NumeroDocumento = c.NumeroDocumento,
                            Sexo = c.Sexo,
                            Telefono = c.Telefono,
                            Cargo = c.Cargo.Descripcion,
                            FechaNacimiento = c.FechaNacimiento,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarEmpleadosDto;
                    }
                }

                // 5. FALLBACK: Si no se encontró nada en las búsquedas específicas (ni con filtros, ni en granular)
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_BUSQUEDA_EMPLEADO);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el empleado, el error tiene relación con la base de datos.");
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_BUSQUEDA_EMPLEADO, sqlEx);
            }
            catch (ExcepcionEmpleado)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el empleado.");
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_BUSQUEDA_EMPLEADO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarEmpleadoServicioAsync(EmpleadoEditarDto empleadoEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string paternoEmpleadoNormalizada = NormalizarCampo(empleadoEditarDto.Paterno);
            string maternoEmpleadoNormalizada = NormalizarCampo(empleadoEditarDto.Materno);
            string nombresEmpleadoNormalizada = NormalizarCampo(empleadoEditarDto.Nombres);

            var empleadoExistente = await _iEmpleadoRepositorio.BuscarEmpleadoAsync(empleadoEditarDto.EmpleadoID);
            var empleadoUnico = empleadoExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (empleadoUnico == null)
            {
                _logger.LogWarning("No se encontró el empleado con ID {EmpleadoID}.", empleadoEditarDto.EmpleadoID);
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_BUSQUEDA_EMPLEADO);
            }

            var empleado = new Empleado
            {
                EmpleadoID = empleadoEditarDto.EmpleadoID,
                Usuario = empleadoUnico.Usuario,
                TipoDocumento = new TipoDocumento { TipoDocumentoID = empleadoEditarDto.TipoDocumentoID },
                Cargo = new Cargo { CargoID = empleadoEditarDto.CargoID },
                Paterno = paternoEmpleadoNormalizada,
                Materno = maternoEmpleadoNormalizada,
                Nombres = nombresEmpleadoNormalizada,
                FechaNacimiento = empleadoEditarDto.FechaNacimiento,
                NumeroDocumento = empleadoEditarDto.NumeroDocumento,
                Sexo = empleadoEditarDto.Sexo,
                Telefono = empleadoEditarDto.Telefono,
                Estado = empleadoUnico.Estado,
                FechaRegistro = empleadoUnico.FechaRegistro
            };

            // 3. Ejecutar la validación (ahora con el Usuario correcto)
            empleado.ValidarEmpleado();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando empleado...");
                await _iEmpleadoRepositorio.EditarEmpleadoAsync(empleado);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el empleado, el error tiene relación con la base de datos.");
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_EDICION_EMPLEADO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar el empleado");
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_EDICION_EMPLEADO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoEmpleadoServicioAsync(int empleadoId, EstadoEmpleado estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del empleado...");
                await _iEmpleadoRepositorio.CambiarEstadoEmpleadoAsync(empleadoId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                _logger.LogInformation($"Empleado cambiado con éxito. ID del rol: {empleadoId}");

                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar estado del empleado, el error tiene relación con la base de datos.");
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_ELIMINACION_EMPLEADO);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al cambiar el estado del paciente");
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_ELIMINACION_EMPLEADO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<EmpleadoListarDto>> ListarEmpleadosPorEstadoServicioAsync(EstadoEmpleado estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Listando empleados...");
                var empleados = await _iEmpleadoRepositorio.ListarEmpleadosPorEstadoAsync(estado);
                if (empleados == null || empleados.Count == 0)
                {
                    throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_VISUALIZACION_EMPLEADO);
                }
                var buscarEmpleadosDto = empleados.Select(c => new EmpleadoListarDto
                {
                    EmpleadoID = c.EmpleadoID,
                    Paterno = c.Paterno,
                    Materno = c.Materno,
                    Nombres = c.Nombres,
                    Cargo = c.Cargo.Descripcion,
                    FechaNacimiento = c.FechaNacimiento,
                    TipoDocumento = c.TipoDocumento.Descripcion,
                    NumeroDocumento = c.NumeroDocumento,
                    Sexo = c.Sexo,
                    Telefono = c.Telefono,
                }).ToList();
                return buscarEmpleadosDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar los empleados, el error tiene relación con la base de datos.");
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_VISUALIZACION_EMPLEADO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar los empleados");
                throw new ExcepcionEmpleado(ExcepcionEmpleado.ERROR_DE_VISUALIZACION_EMPLEADO);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
