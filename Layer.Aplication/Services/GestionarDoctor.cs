using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Security;
using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using static Layer.Domain.Entities.Doctor;

namespace Layer.Aplication.Services
{
    public class GestionarDoctor(IDoctorRepositorio iDoctorRepositorio, IUsuarioRepositorio iUsuarioRepositorio, IDataAccess iDataAccess, ILogger<GestionarDoctor> logger) : BaseService
    {
        private readonly IDoctorRepositorio _iDoctorRepositorio = iDoctorRepositorio;
        private readonly IUsuarioRepositorio _iUsuarioRepositorio = iUsuarioRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarDoctor> _logger = logger;

        public async Task<int> CrearDoctorServicioAsync(DoctorCrearDto doctorCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string paternoDoctorNormalizada = NormalizarCampo(doctorCrearDto.Paterno);
            string maternoDoctorNormalizada = NormalizarCampo(doctorCrearDto.Materno);
            string nombresDoctorNormalizada = NormalizarCampo(doctorCrearDto.Nombres);


            var doctorExistente = await _iDoctorRepositorio.VerificarSiDoctorExistePorNumeroDocumentoAsync(doctorCrearDto.NumeroDocumento);
            if (doctorExistente)
            {
                _logger.LogInformation("El numero de documento del doctor ya existe. La creación se finalizo");
                throw new ExcepcionDoctor($"{ExcepcionDoctor.ERROR_DE_DUPLICACION_DE_DOCTOR}{doctorCrearDto.NumeroDocumento}");
            }

            string baseUsername = (doctorCrearDto.Nombres.Substring(0, 1) + doctorCrearDto.Paterno + doctorCrearDto.Materno.Substring(0, 1))
                                    .ToLowerInvariant()
                                    .Replace(" ", ""); // Limpiar espacios si los hubiera

            string finalUsername = baseUsername;
            int counter = 0;

            while (await _iUsuarioRepositorio.VerificarSiUsuarioExistePorNombreAsync(finalUsername))
            {
                counter++;
                finalUsername = baseUsername + counter;
            }

            // 3. GENERACIÓN DE HASH Y SALT SEGUROS (C#)
            SecurityHelper.CrearPasswordHash(doctorCrearDto.Contrasena, out byte[] passwordHash, out byte[] passwordSalt);

            // 4. CREACIÓN Y VALIDACIÓN DE ENTIDADES

            // a) Entidad Usuario
            var usuario = new Usuario
            {
                Rol = new Rol { RolID = 2 }, // Asumimos 2 es el ID de Rol para Doctor
                UsuarioNombre = finalUsername,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Correo = doctorCrearDto.Correo,
                FechaRegistro = DateTime.Now.Date,
                Estado = (EstadoGeneral)EstadoGeneral.Activo // 31
            };
            usuario.ValidacionesUsuario();

            _logger.LogInformation("Iniciando la creación del doctor");
            var doctor = new Doctor
            {
                Usuario = usuario,
                Especialidad = new Especialidad { EspecialidadID = doctorCrearDto.EspecialidadId },
                TipoDocumento = new TipoDocumento { TipoDocumentoID = doctorCrearDto.TipoDocumentoId },
                TipoContrato = new TipoContrato { TipoContratoID = doctorCrearDto.TipoContratoId },
                Paterno = paternoDoctorNormalizada,
                Materno = maternoDoctorNormalizada,
                Nombres = nombresDoctorNormalizada,
                NumeroDocumento = doctorCrearDto.NumeroDocumento,
                Sexo = doctorCrearDto.Sexo,
                Telefono = doctorCrearDto.Telefono,
                Estado = (EstadoDoctor)doctorCrearDto.Estado
            };
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();

                // 5a. PERSISTIR USUARIO y obtener su ID
                var usuarioId = await _iUsuarioRepositorio.CrearUsuarioAsync(usuario);
                // 5b. ASIGNAR EL ID DE USUARIO (clave foránea) al Doctor
                doctor.Usuario.UsuarioID = usuarioId;
                doctor.ValidacionesDoctor();
                // 5c. PERSISTIR DOCTOR
                var idoctor = await _iDoctorRepositorio.CrearDoctorAsync(doctor);
                await _iDataAccess.TerminarTransaccionAsync();
                return idoctor;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error SQL al crear el doctor y usuario: {Message}", SqlEx.Message);
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_CREACION, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear el doctor y usuario: {Message}", ex.Message);
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_CREACION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // En Layer.Aplication/Services/GestionarDoctor.cs

        public async Task<IEnumerable<DoctorBuscarDto>> BuscarDoctorServicioAsync(int? doctorId = null, int? doctorEspecialidadId = null, int? doctorTipoContrato = null, string? numeroDocumento = null, EstadoDoctor? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando doctor con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros
                // Asumiendo que el repositorio maneja todos los 5 parámetros (doctorId, especialidad, contrato, documento, estado)
                var doctores = await _iDoctorRepositorio.BuscarDoctorAsync(doctorId, doctorEspecialidadId, doctorTipoContrato, numeroDocumento, estado);

                if (doctores != null && doctores.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    var listaDoctoresDto = doctores.Select(c => new DoctorBuscarDto
                    {
                        DoctorId = c.DoctorID,
                        Paterno = c.Paterno,
                        Materno = c.Materno,
                        Nombres = c.Nombres,
                        Especialidad = c.Especialidad.Descripcion,
                        TipoContrato = c.TipoContrato.Descripcion, // <-- Mapeo usando la descripción
                        NumeroDocumento = c.NumeroDocumento,
                        Sexo = c.Sexo,
                        Telefono = c.Telefono,
                        Estado = (int)c.Estado
                    }).ToList();

                    return listaDoctoresDto;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS ---

                // 2. CASO 1: doctorId está presente. Verificamos si existe SÓLO por ID y si los filtros fallaron.
                if (doctorId.HasValue)
                {
                    // Buscamos el doctor SOLAMENTE por ID (pasando null a los demás filtros)
                    var doctoresSoloId = await _iDoctorRepositorio.BuscarDoctorAsync(doctorId, null, null, null, null);
                    var doctorUnico = doctoresSoloId?.FirstOrDefault();

                    if (doctorUnico != null)
                    {
                        // El ID es válido. Ahora, verificamos el conflicto con los demás filtros.

                        // Conflicto 2a: ID vs ID de Especialidad
                        if (doctorEspecialidadId.HasValue && doctorUnico.Especialidad.EspecialidadID != doctorEspecialidadId.Value)
                        {
                            _logger.LogWarning($"El ID {doctorId.Value} existe, pero la Especialidad ID ({doctorEspecialidadId.Value}) no coincide con la real ({doctorUnico.Especialidad.EspecialidadID}).");
                            throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_DOCTOR);
                        }

                        // Conflicto 2b: ID vs ID de Tipo de Contrato (NUEVA VALIDACIÓN)
                        if (doctorTipoContrato.HasValue && doctorUnico.TipoContrato.TipoContratoID != doctorTipoContrato.Value)
                        {
                            _logger.LogWarning($"El ID {doctorId.Value} existe, pero el Tipo de Contrato ID ({doctorTipoContrato.Value}) no coincide con el real ({doctorUnico.TipoContrato.TipoContratoID}).");
                            throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_DOCTOR);
                        }

                        // Conflicto 2c: ID vs Número de Documento
                        if (!string.IsNullOrEmpty(numeroDocumento) && !doctorUnico.NumeroDocumento.Equals(numeroDocumento, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {doctorId.Value} existe, pero el Número de Documento proporcionado '{numeroDocumento}' no coincide con el real '{doctorUnico.NumeroDocumento}'.");
                            throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_DOCTOR);
                        }

                        // Conflicto 2d: ID vs Estado
                        if (estado.HasValue && doctorUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {doctorId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{doctorUnico.Estado}'.");
                            throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_ID_Y_ESTADO_ASOCIADO_DOCTOR);
                        }

                        // Si no hay conflictos, devolvemos el doctor encontrado por ID.
                        var listaDoctoresDto = doctoresSoloId.Select(c => new DoctorBuscarDto
                        {
                            DoctorId = c.DoctorID,
                            Paterno = c.Paterno,
                            Materno = c.Materno,
                            Nombres = c.Nombres,
                            Especialidad = c.Especialidad.Descripcion,
                            TipoContrato = c.TipoContrato.Descripcion,
                            NumeroDocumento = c.NumeroDocumento,
                            Sexo = c.Sexo,
                            Telefono = c.Telefono,
                            Estado = (int)c.Estado
                        }).ToList();
                        return listaDoctoresDto;
                    }
                }

                // 3. CASO 2: doctorId NO está presente, pero numeroDocumento SÍ está presente.
                if (!doctorId.HasValue && !string.IsNullOrEmpty(numeroDocumento))
                {
                    // Búsqueda solo por Número de Documento (pasando null a los demás filtros)
                    var doctoresSoloNumeroDocumento = await _iDoctorRepositorio.BuscarDoctorAsync(null, null, null, numeroDocumento, null);
                    var doctorUnico = doctoresSoloNumeroDocumento?.FirstOrDefault();

                    if (doctorUnico != null)
                    {
                        // El Número de Documento es válido. Ahora, verificamos el conflicto.

                        // Conflicto 3a: NumeroDocumento vs EspecialidadID
                        if (doctorEspecialidadId.HasValue && doctorUnico.Especialidad.EspecialidadID != doctorEspecialidadId.Value)
                        {
                            _logger.LogWarning($"El Número de Documento '{numeroDocumento}' existe, pero la Especialidad ID '{doctorEspecialidadId.Value}' no coincide con la real '{doctorUnico.Especialidad.EspecialidadID}'.");
                            throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_DOCTOR);
                        }

                        // Conflicto 3b: NumeroDocumento vs TipoContratoID (NUEVA VALIDACIÓN)
                        if (doctorTipoContrato.HasValue && doctorUnico.TipoContrato.TipoContratoID != doctorTipoContrato.Value)
                        {
                            _logger.LogWarning($"El Número de Documento '{numeroDocumento}' existe, pero el Tipo de Contrato ID '{doctorTipoContrato.Value}' no coincide con el real '{doctorUnico.TipoContrato.TipoContratoID}'.");
                            throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_DOCTOR);
                        }

                        // Conflicto 3c: NumeroDocumento vs Estado
                        if (estado.HasValue && doctorUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El número de documento '{numeroDocumento}' es correcto, pero no coincide con el estado {estado.Value}.");
                            throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_DOCTOR);
                        }

                        // Si no hay conflictos, devolvemos el doctor encontrado por Número de Documento.
                        var listaDoctoresDto = doctoresSoloNumeroDocumento.Select(c => new DoctorBuscarDto
                        {
                            DoctorId = c.DoctorID,
                            Paterno = c.Paterno,
                            Materno = c.Materno,
                            Nombres = c.Nombres,
                            Especialidad = c.Especialidad.Descripcion,
                            TipoContrato = c.TipoContrato.Descripcion,
                            NumeroDocumento = c.NumeroDocumento,
                            Sexo = c.Sexo,
                            Telefono = c.Telefono,
                            Estado = (int)c.Estado
                        }).ToList();
                        return listaDoctoresDto;
                    }
                }

                // 4. FALLBACK: Si no se encontró nada en las búsquedas
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_BUSQUEDA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el doctor, el error tiene relación con la base de datos.");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_BUSQUEDA, sqlEx);
            }
            catch (ExcepcionDoctor)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el doctor.");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_BUSQUEDA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<bool> EditarDoctorServicioAsync(DoctorEditarDto doctorEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string paternoDoctorNormalizada = NormalizarCampo(doctorEditarDto.Paterno);
            string maternoDoctorNormalizada = NormalizarCampo(doctorEditarDto.Materno);
            string nombresDoctorNormalizada = NormalizarCampo(doctorEditarDto.Nombres);

            var doctorExistente = await _iDoctorRepositorio.BuscarDoctorAsync(doctorEditarDto.DoctorId);
            var doctorUnico = doctorExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (doctorUnico == null)
            {
                _logger.LogWarning("No se encontro el Doctor con ID {DoctorID}", doctorEditarDto.DoctorId);
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_BUSQUEDA);
            }
            var doctor = new Doctor
            {
                DoctorID = doctorEditarDto.DoctorId,
                Usuario = new Usuario { UsuarioID = doctorUnico.Usuario.UsuarioID },
                Especialidad = new Especialidad { EspecialidadID = doctorEditarDto.EspecialidadId },
                TipoDocumento = new TipoDocumento { TipoDocumentoID = doctorEditarDto.TipoDocumentoId },
                TipoContrato = new TipoContrato { TipoContratoID = doctorEditarDto.TipoContratoId },
                Paterno = paternoDoctorNormalizada,
                Materno = maternoDoctorNormalizada,
                Nombres = nombresDoctorNormalizada,
                NumeroDocumento = doctorEditarDto.NumeroDocumento,
                Sexo = doctorEditarDto.Sexo,
                Telefono = doctorEditarDto.Telefono,
                Estado = doctorUnico.Estado
            };
            doctor.ValidacionesEditarDoctor();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando doctor");
                await _iDoctorRepositorio.EditarDoctorAsync(doctor);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el doctor, el error tiene relación con la base de datos");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_EDICION);
            }
            catch
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError("Error al editar el doctor");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_EDICION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoDoctorServicioAsync(int doctorId, EstadoDoctor estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del doctor");
                await _iDoctorRepositorio.CambiarEstadoDoctorAsync(doctorId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                _logger.LogInformation($"Estado del doctor cambiado con éxito. ID del Doctor: {doctorId}");
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al eliminar el doctor, el error tiene relación con la base de datos");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_ELIMINACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al eliminar el doctor");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_ELIMINACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        // En SistemaCitasLaredo/Layer.Aplication/Services/GestionarDoctor.cs

        public async Task<List<DoctorListarDto>> ListarDoctoresPorEstadoServicioAsync(EstadoDoctor estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();

                // 1. Llamada al repositorio para obtener la lista de entidades Doctor
                var doctores = await _iDoctorRepositorio.ListarDoctoresPorEstadoAsync(estado);

                if (doctores == null || doctores.Count == 0)
                {
                    // Si la lista está vacía, lanzamos la excepción de negocio
                    _logger.LogInformation("No se encontraron doctores por el estado elegido.");
                    throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION);
                }

                // 2. Mapeo de la lista de entidades Doctor a la lista de DTOs
                var listaDoctoresDto = doctores.Select(c => new DoctorListarDto
                {
                    DoctorId = c.DoctorID,
                    // Mapeo de propiedades simples
                    Paterno = c.Paterno,
                    Materno = c.Materno,
                    Nombres = c.Nombres,
                    // Mapeo de la descripción de la especialidad (anidada)
                    Especialidad = c.Especialidad.Descripcion,
                    TipoContrato = c.TipoContrato.Descripcion,
                    NumeroDocumento = c.NumeroDocumento,
                    Sexo = c.Sexo,
                    Telefono = c.Telefono
                }).ToList();

                // 3. Devolvemos el DTO
                return listaDoctoresDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, $"Error de base de datos (SQL) al listar los doctores activos. Código: {SqlEx.Number}. Mensaje: {SqlEx.Message}");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION, SqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error inesperado al listar los doctores activos. Tipo: {ex.GetType().Name}. Mensaje: {ex.Message}");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<DoctorListarPorEspecialidadDto>> ListarDoctoresPorEstadoServicioAsync(int especialidadId)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();

                // 1. Llamada al repositorio para obtener la lista de entidades Doctor
                var doctores = await _iDoctorRepositorio.ListarDoctoresPorEspecialidad(especialidadId);

                if (doctores == null || doctores.Count == 0)
                {
                    // Si la lista está vacía, lanzamos la excepción de negocio
                    _logger.LogInformation("No se encontraron doctores por el estado elegido.");
                    throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION);
                }

                // 2. Mapeo de la lista de entidades Doctor a la lista de DTOs
                var listaDoctoresDto = doctores.Select(c => new DoctorListarPorEspecialidadDto
                {
                    DoctorId = c.DoctorID,
                    // Mapeo de propiedades simples
                    Paterno = c.Paterno,
                    Materno = c.Materno,
                    Nombres = c.Nombres
                }).ToList();

                // 3. Devolvemos el DTO
                return listaDoctoresDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, $"Error de base de datos (SQL) al listar los doctores activos. Código: {SqlEx.Number}. Mensaje: {SqlEx.Message}");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION, SqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error inesperado al listar los doctores activos. Tipo: {ex.GetType().Name}. Mensaje: {ex.Message}");
                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<DoctorBusquedaPorNombre>> BuscarDoctorPorNombreServicioAsync(string doctorNombre)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();

                var doctores = await _iDoctorRepositorio.BuscarDoctorPorNombreAsync(doctorNombre);

                if (doctores == null || !doctores.Any())
                {
                    _logger.LogInformation("No se encontraron doctores por el nombre elegido.");
                    throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION);
                }
                return doctores.Select(c => new DoctorBusquedaPorNombre
                {
                    DoctorID = c.DoctorID,
                    NombreCompleto = c.NombreCompleto
                }).ToList();
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx,
                    "Error SQL al buscar doctores por nombre. Código: {Codigo}. Mensaje: {Mensaje}",
                    sqlEx.Number, sqlEx.Message);

                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error inesperado al buscar doctores por nombre. Tipo: {Tipo}. Mensaje: {Mensaje}",
                    ex.GetType().Name, ex.Message);

                throw new ExcepcionDoctor(ExcepcionDoctor.ERROR_DE_VISUALIZACION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

    }
}
