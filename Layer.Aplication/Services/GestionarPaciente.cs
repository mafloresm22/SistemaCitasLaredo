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
    public class GestionarPaciente(IPacienteRepositorio iPacienteRepositorio, IUsuarioRepositorio iUsuarioRepositorio, IDataAccess iDataAccess, ILogger<GestionarPaciente> logger) : BaseService
    {
        private readonly IPacienteRepositorio _iPacienteRepositorio = iPacienteRepositorio;
        private readonly IUsuarioRepositorio _iUsuarioRepositorio = iUsuarioRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarPaciente> _logger = logger;

        public async Task<Paciente.PacienteRegistroMovilResponse> ActivarPacienteMovilServicioAsync(PacienteActivacionMovilDto dto)
        {
            // 1. Generación de Hash y Salt Seguros (Lógica de seguridad en la Capa 2)
            SecurityHelper.CrearPasswordHash(dto.Contrasena, out byte[] passwordHash, out byte[] passwordSalt);

            try
            {
                await _iDataAccess.AbrirConexionAsync();

                // 3. Llamada al Repositorio. El SP gestiona la validación de identidad, unicidad de nombre de usuario y la transacción.
                var resultado = await _iPacienteRepositorio.ActivarPacienteMovilAsync(
                    dto.NumeroHistoriaClinica,
                    dto.FechaNacimiento,
                    dto.PacienteTipoDocumentoID,
                    dto.NumeroDocumento,
                    dto.Sexo,
                    dto.Telefono,
                    dto.DivisionTerritorialID,
                    dto.Direccion,
                    dto.Correo,
                    passwordHash,
                    passwordSalt
                );

                await _iDataAccess.CerrarConexionAsync();

                if (!resultado.Success)
                {
                    // 4. Manejo de errores de negocio devueltos por el SP
                    _logger.LogWarning("Fallo en la activación de cuenta móvil: {Message}", resultado.Message);
                    // Relanza el error como una excepción de negocio, usando el mensaje descriptivo de la BD
                    throw new ExcepcionPaciente(resultado.Message);
                }

                _logger.LogInformation("Activación de paciente exitosa. Usuario: {UsuarioNombre}", resultado.UsuarioNombre);

                return resultado;
            }
            catch (ExcepcionPaciente)
            {
                // Relanza las excepciones de negocio
                throw;
            }
            catch (Exception ex)
            {
                // Manejo de errores inesperados (conexión, mapeo, etc.)
                _logger.LogError(ex, "Error general en el proceso de activación de la cuenta móvil.");
                throw new ExcepcionPaciente("Error interno al intentar activar la cuenta del paciente.", ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<Paciente.PacienteRegistroMovilResponse> RegistrarPacienteDependienteResponsableServicio(PacienteActivaciondDependienteResponsableMovilDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();

                // Llamada al repositorio (SP)
                var resultado = await _iPacienteRepositorio.RegistrarPacienteDependienteResponsableAsync(
                    dto.NumeroHistoriaClinica,
                    dto.FechaNacimiento,
                    dto.PacienteTipoDocumentoID,
                    dto.NumeroDocumento,
                    dto.Sexo,
                    dto.Telefono,
                    dto.DivisionTerritorialID,
                    dto.Direccion,
                    dto.ResponsableUsuarioID,      // 👈 NUEVO
                    dto.TipoFamiliarID            // 👈 NUEVO
                );

                if (!resultado.Success)
                {
                    _logger.LogWarning("Fallo al registrar paciente dependiente: {Mensaje}", resultado.Message);
                    throw new ExcepcionPaciente(resultado.Message);
                }

                _logger.LogInformation("Paciente dependiente registrado con éxito. PacienteID: {PacienteID}", resultado.PacienteID);

                return resultado;
            }
            catch (ExcepcionPaciente)
            {
                // Re-lanzar excepciones de negocio sin modificar
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en RegistrarPacienteDependienteResponsableServicio.");
                throw new ExcepcionPaciente("Ocurrió un error interno al registrar al paciente dependiente.", ex);
            }
            finally
            {
                // Se cierra incluso si el repo lanza error (buena práctica)
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<int> CrearPacienteServicioAsync(PacienteCrearDto pacienteCrearDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string paternoPacienteNormalizada = NormalizarCampo(pacienteCrearDto.Paterno);
            string maternoPacienteNormalizada = NormalizarCampo(pacienteCrearDto.Materno);
            string nombresPacienteNormalizada = NormalizarCampo(pacienteCrearDto.Nombres);
            string direccionPacienteNormalizada = NormalizarCampo(pacienteCrearDto.Direccion);


            var pacienteExistente = await _iPacienteRepositorio.VerificarSiPacienteExistePorNumeroDocumentoAsync(pacienteCrearDto.NumeroDocumento);
            if (pacienteExistente)
            {
                _logger.LogInformation("El paciente ya existe. La creación se finalizo");
                throw new ExcepcionPaciente($"{ExcepcionPaciente.ERROR_DE_DUPLICACION_DE_PACIENTE}{pacienteCrearDto.NumeroDocumento}");
            }

            string baseUsername = (pacienteCrearDto.Nombres.Substring(0, 1) + pacienteCrearDto.Paterno + pacienteCrearDto.Materno.Substring(0, 1))
                                .ToLowerInvariant()
                                .Replace(" ", "");

            string finalUsername = baseUsername;
            int counter = 0;

            while (await _iUsuarioRepositorio.VerificarSiUsuarioExistePorNombreAsync(finalUsername))
            {
                counter++;
                finalUsername = baseUsername + counter;
            }

            // 2. Generación de Hash y Salt Seguros
            SecurityHelper.CrearPasswordHash(pacienteCrearDto.Contrasena, out byte[] passwordHash, out byte[] passwordSalt);

            // 3. Creación y Validación de Entidad USUARIO
            var usuario = new Usuario
            {
                Rol = new Rol { RolID = 1 }, // Asumimos 1 es el ID de Rol para Paciente/Cliente
                UsuarioNombre = finalUsername,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Correo = pacienteCrearDto.Correo,
                FechaRegistro = DateTime.Now.Date,
                Estado = (EstadoGeneral)EstadoGeneral.Activo // 31
            };
            usuario.ValidacionesUsuario();

            _logger.LogInformation("Creando paciente...");
            var paciente = new Paciente
            {
                Usuario = usuario, // <--- Se asigna la entidad Usuario (sin ID aún)
                TipoDocumento = new TipoDocumento { TipoDocumentoID = pacienteCrearDto.PacienteTipoDocumentoId },
                Paterno = paternoPacienteNormalizada,
                Materno = maternoPacienteNormalizada,
                Nombres = nombresPacienteNormalizada,
                FechaNacimiento = pacienteCrearDto.FechaNacimiento,
                NumeroDocumento = pacienteCrearDto.NumeroDocumento,
                NumeroHistoriaClinica = pacienteCrearDto.NumeroHistoriaClinica,
                Sexo = pacienteCrearDto.Sexo,
                Telefono = pacienteCrearDto.Telefono,
                DivisionTerritorial = new DivisionTerritorial { DivisionTerritorialID = pacienteCrearDto.DivisionTerritorialId },
                Direccion = direccionPacienteNormalizada,
                FechaRegistro = pacienteCrearDto.FechaRegistro,
                Estado = (EstadoPaciente)pacienteCrearDto.Estado
            };
            // 4. Se omite la validación del paciente aquí.
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();

                // 5a. PERSISTIR USUARIO y obtener su ID
                var usuarioId = await _iUsuarioRepositorio.CrearUsuarioAsync(usuario);

                // 5b. ASIGNAR EL ID DE USUARIO (clave foránea) al Paciente
                paciente.Usuario.UsuarioID = usuarioId;

                // 5c. VALIDAR PACIENTE AHORA CON EL ID VÁLIDO (CRÍTICO)
                paciente.ValidacionesPaciente();

                // 5d. PERSISTIR PACIENTE
                var id = await _iPacienteRepositorio.CrearPacienteAsync(paciente);
                await _iDataAccess.TerminarTransaccionAsync();
                return id;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error SQL al crear el paciente y usuario: {Message}", SqlEx.Message);
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_CREACION, SqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al crear el paciente y usuario: {Message}", ex.Message);
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_CREACION, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<IEnumerable<PacienteBuscarDto>> BuscarPacienteServicioAsync(int? pacienteId = null, string? numeroDocumento = null, string? numeroHistoriaClinica = null, EstadoPaciente? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando paciente con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros combinados
                var pacientes = await _iPacienteRepositorio.BuscarPacienteAsync(pacienteId, numeroDocumento, numeroHistoriaClinica, estado);

                if (pacientes != null && pacientes.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    var buscarPacientesDto = pacientes.Select(c => new PacienteBuscarDto
                    {
                        PacienteId = c.PacienteID,
                        Paterno = c.Paterno,
                        Materno = c.Materno,
                        Nombres = c.Nombres,
                        TipoDocumento = c.TipoDocumento.Descripcion,
                        NumeroDocumento = c.NumeroDocumento,
                        Sexo = c.Sexo,
                        NumeroHistoriaClinica = c.NumeroHistoriaClinica,
                        FechaNacimiento = c.FechaNacimiento,
                        Telefono = c.Telefono,
                        Direccion = c.Direccion,
                        Estado = (int)c.Estado
                    }).ToList();
                    return buscarPacientesDto;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: PacienteId está presente. Verificamos si existe SÓLO por ID.
                if (pacienteId.HasValue)
                {
                    // Buscamos el paciente SOLAMENTE por ID.
                    var pacienteSoloId = await _iPacienteRepositorio.BuscarPacienteAsync(pacienteId, null, null, null);
                    var pacienteUnico = pacienteSoloId?.FirstOrDefault();

                    if (pacienteUnico != null)
                    {
                        // Conflicto 2a: ID vs Número de Documento
                        if (!string.IsNullOrEmpty(numeroDocumento) && !pacienteUnico.NumeroDocumento.Equals(numeroDocumento, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {pacienteId.Value} existe, pero el Número de Documento proporcionado '{numeroDocumento}' no coincide con el real '{pacienteUnico.NumeroDocumento}'.");
                            throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_PACIENTE);
                        }

                        // Conflicto 2b: ID vs Número de Historia Clínica
                        if (!string.IsNullOrEmpty(numeroHistoriaClinica) && !pacienteUnico.NumeroHistoriaClinica.Equals(numeroHistoriaClinica, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {pacienteId.Value} existe, pero el Número de Historia Clínica proporcionado '{numeroHistoriaClinica}' no coincide con el real '{pacienteUnico.NumeroHistoriaClinica}'.");
                            throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_PACIENTE);
                        }

                        // Conflicto 2c: ID vs Estado
                        if (estado.HasValue && pacienteUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {pacienteId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{pacienteUnico.Estado}'.");
                            throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_ID_Y_ESTADO_ASOCIADO_PACIENTE);
                        }

                        // ************ INICIO DE LA CORRECCIÓN (CASO 2) ************
                        // Si llegamos aquí, se encontró por ID y los filtros coinciden o son null. Retornamos.
                        var buscarPacientesDto = pacienteSoloId.Select(c => new PacienteBuscarDto
                        {
                            PacienteId = c.PacienteID,
                            Paterno = c.Paterno,
                            Materno = c.Materno,
                            Nombres = c.Nombres,
                            TipoDocumento = c.TipoDocumento.Descripcion,
                            NumeroDocumento = c.NumeroDocumento,
                            Sexo = c.Sexo,
                            NumeroHistoriaClinica = c.NumeroHistoriaClinica,
                            FechaNacimiento = c.FechaNacimiento,
                            Telefono = c.Telefono,
                            Direccion = c.Direccion,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarPacientesDto;
                        // ************ FIN DE LA CORRECCIÓN ************
                    }
                }

                // 3. CASO 2: PacienteId NO está presente, pero NumeroDocumento SÍ está presente.
                if (!pacienteId.HasValue && !string.IsNullOrEmpty(numeroDocumento))
                {
                    // Buscamos solo por Número de Documento. (null, numeroDocumento, null, null)
                    var pacienteSoloDocumento = await _iPacienteRepositorio.BuscarPacienteAsync(null, numeroDocumento, null, null);
                    var pacienteUnico = pacienteSoloDocumento?.FirstOrDefault();

                    if (pacienteUnico != null)
                    {
                        // Conflicto 3a: NumeroDocumento vs Numero de Historia Clínica
                        if (!string.IsNullOrEmpty(numeroHistoriaClinica) && !pacienteUnico.NumeroHistoriaClinica.Equals(numeroHistoriaClinica, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El Número de Documento '{numeroDocumento}' existe, pero el Número de Historia Clínica '{numeroHistoriaClinica}' no coincide con el real '{pacienteUnico.NumeroHistoriaClinica}'.");
                            throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_PACIENTE);
                        }

                        // Conflicto 3b: NumeroDocumento vs Estado
                        if (estado.HasValue && pacienteUnico.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El número de documento '{numeroDocumento}' es correcto, pero no coincide con el estado {estado.Value}.");
                            throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_ID_Y_ESTADO_ASOCIADO_PACIENTE);
                        }

                        // ************ INICIO DE LA CORRECCIÓN (CASO 3) ************
                        // Si llegamos aquí, se encontró por Documento y los filtros coinciden o son null. Retornamos.
                        var buscarPacientesDto = pacienteSoloDocumento.Select(c => new PacienteBuscarDto
                        {
                            PacienteId = c.PacienteID,
                            Paterno = c.Paterno,
                            Materno = c.Materno,
                            Nombres = c.Nombres,
                            TipoDocumento = c.TipoDocumento.Descripcion,
                            NumeroDocumento = c.NumeroDocumento,
                            Sexo = c.Sexo,
                            NumeroHistoriaClinica = c.NumeroHistoriaClinica,
                            FechaNacimiento = c.FechaNacimiento,
                            Telefono = c.Telefono,
                            Direccion = c.Direccion,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarPacientesDto;
                        // ************ FIN DE LA CORRECCIÓN ************
                    }
                }

                // 4. CASO 3: Solo se usa NumeroHistoriaClinica (y no se usó PacienteId ni NumeroDocumento).
                if (!pacienteId.HasValue && string.IsNullOrEmpty(numeroDocumento) && !string.IsNullOrEmpty(numeroHistoriaClinica))
                {
                    // Buscamos solo por Número de Historia Clínica. (null, null, numeroHistoriaClinica, null)
                    var pacienteSoloHistoria = await _iPacienteRepositorio.BuscarPacienteAsync(null, null, numeroHistoriaClinica, null);
                    var pacienteUnico = pacienteSoloHistoria?.FirstOrDefault();

                    if (pacienteUnico != null)
                    {
                        if (estado.HasValue && pacienteUnico.Estado != estado.Value)
                        {
                            // Conflicto: Historia Clínica vs Estado
                            _logger.LogWarning($"El número de historia clínica '{numeroHistoriaClinica}' es correcto, pero no coincide con el estado {estado.Value}.");
                            throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_ID_Y_ESTADO_ASOCIADO_PACIENTE);
                        }

                        // ************ INICIO DE LA CORRECCIÓN (CASO 4) ************
                        // Si llegamos aquí, se encontró por Historia Clínica y el estado coincide o es null. Retornamos.
                        var buscarPacientesDto = pacienteSoloHistoria.Select(c => new PacienteBuscarDto
                        {
                            PacienteId = c.PacienteID,
                            Paterno = c.Paterno,
                            Materno = c.Materno,
                            Nombres = c.Nombres,
                            TipoDocumento = c.TipoDocumento.Descripcion,
                            NumeroDocumento = c.NumeroDocumento,
                            Sexo = c.Sexo,
                            NumeroHistoriaClinica = c.NumeroHistoriaClinica,
                            FechaNacimiento = c.FechaNacimiento,
                            Telefono = c.Telefono,
                            Direccion = c.Direccion,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarPacientesDto;
                        // ************ FIN DE LA CORRECCIÓN ************
                    }
                }

                // 5. FALLBACK: Si no se encontró nada en las búsquedas específicas (ni con filtros, ni en granular)
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_BUSQUEDA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el paciente, el error tiene relación con la base de datos.");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_BUSQUEDA, sqlEx);
            }
            catch (ExcepcionPaciente)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el paciente.");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_BUSQUEDA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<PacienteBuscarParaRegistroDto>> BuscarPacienteParaRegistroServicioAsync(
            string? numeroDocumento = null,
            string? numeroHistoriaClinica = null,
            DateTime? fechaNacimiento = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando paciente para registro/activación por filtros.");

                // 1. Llamada al Repositorio (Capa 3)
                var pacientes = await _iPacienteRepositorio.BuscarPacienteParaRegistroAsync(
                    numeroDocumento,
                    numeroHistoriaClinica,
                    fechaNacimiento);

                // 2. Validación de resultados
                if (pacientes == null || !pacientes.Any())
                {
                    _logger.LogWarning("No se encontraron pacientes para registro/activación con los filtros proporcionados.");
                    // Lanza la excepción si no se encuentra el paciente (Caso 5 del ejemplo de búsqueda)
                    throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_BUSQUEDA);
                }

                // 3. Mapeo al DTO de la Capa de Aplicación
                var buscarPacientesDto = pacientes.Select(c => new PacienteBuscarParaRegistroDto
                {
                    PacienteId = c.PacienteID,
                    Paterno = c.Paterno,
                    Materno = c.Materno,
                    Nombres = c.Nombres,
                    TipoDocumento = c.TipoDocumento.TipoDocumentoID,
                    NumeroDocumento = c.NumeroDocumento,
                    Sexo = c.Sexo,
                    NumeroHistoriaClinica = c.NumeroHistoriaClinica,
                    FechaNacimiento = c.FechaNacimiento,
                    Telefono = c.Telefono,
                    DivisionTerritorial = c.DivisionTerritorial.DivisionTerritorialID,
                    Direccion = c.Direccion
                }).ToList();

                return buscarPacientesDto;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar el paciente para registro, el error tiene relación con la base de datos.");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_BUSQUEDA, sqlEx);
            }
            catch (ExcepcionPaciente)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar el paciente para registro.");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_BUSQUEDA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<bool> EditarPacienteServicioAsync(PacienteEditarDto pacienteEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            string paternoPacienteNormalizada = NormalizarCampo(pacienteEditarDto.Paterno);
            string maternoPacienteNormalizada = NormalizarCampo(pacienteEditarDto.Materno);
            string nombresPacienteNormalizada = NormalizarCampo(pacienteEditarDto.Nombres);
            string direccionPacienteNormalizada = NormalizarCampo(pacienteEditarDto.Direccion);

            var pacienteExistente = await _iPacienteRepositorio.BuscarPacienteAsync(pacienteEditarDto.PacienteId, null, null, null);
            var pacienteUnico = pacienteExistente?.FirstOrDefault();
            await _iDataAccess.CerrarConexionAsync();

            if (pacienteUnico == null)
            {
                _logger.LogWarning("No se encontró el paciente con ID {PacienteId}.", pacienteEditarDto.PacienteId);
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_BUSQUEDA);
            }

            var paciente = new Paciente
            {
                PacienteID = pacienteEditarDto.PacienteId,
                TipoDocumento = new TipoDocumento { TipoDocumentoID = pacienteEditarDto.PacienteTipoDocumentoId },
                Paterno = paternoPacienteNormalizada,
                Materno = maternoPacienteNormalizada,
                Nombres = nombresPacienteNormalizada,
                FechaNacimiento = pacienteEditarDto.FechaNacimiento,
                NumeroDocumento = pacienteEditarDto.NumeroDocumento,
                NumeroHistoriaClinica = pacienteEditarDto.NumeroHistoriaClinica,
                Sexo = pacienteEditarDto.Sexo,
                Telefono = pacienteEditarDto.Telefono,
                DivisionTerritorial = new DivisionTerritorial { DivisionTerritorialID = pacienteEditarDto.DivisionTerritorialId },
                Direccion = direccionPacienteNormalizada,
                Estado = pacienteUnico.Estado
            };
            paciente.ValidacionesPaciente();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Editando paciente...");
                await _iPacienteRepositorio.EditarPacienteAsync(paciente);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar el paciente, el error tiene relación con la base de datos.");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_EDICION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al editar el paciente");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_EDICION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<bool> EditarPacienteMovilAsync(PacienteEditarMovilDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            // Buscar paciente
            var pacienteExistente = await _iPacienteRepositorio.BuscarPacienteAsync(dto.PacienteId, null, null, null);
            var paciente = pacienteExistente?.FirstOrDefault();

            await _iDataAccess.CerrarConexionAsync();

            if (paciente == null)
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_BUSQUEDA);

            // Valores finales
            var telefonoFinal = string.IsNullOrWhiteSpace(dto.Telefono)
                ? paciente.Telefono
                : dto.Telefono;

            var direccionFinal = string.IsNullOrWhiteSpace(dto.Direccion)
                ? paciente.Direccion
                : dto.Direccion;

            var divisionFinal = dto.DivisionTerritorialId
                ?? paciente.DivisionTerritorial?.DivisionTerritorialID;

            var correoFinal = string.IsNullOrWhiteSpace(dto.Correo)
                ? paciente.Usuario?.Correo
                : dto.Correo;

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();

                await _iPacienteRepositorio.EditarPacienteMovilAsync(
                    paciente.PacienteID,
                    telefonoFinal,
                    divisionFinal,
                    direccionFinal,
                    correoFinal
                );

                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "SQL ERROR: {Message}", ex.Message);
                throw; // <-- lanza el error real para verlo en Postman
            }

            catch
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_EDICION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoPacienteServicioAsync(int pacienteId, EstadoPaciente estado)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                _logger.LogInformation("Cambiando estado del paciente...");
                await _iPacienteRepositorio.CambiarEstadoPacienteAsync(pacienteId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                _logger.LogInformation($"Paciente cambiado con éxito. ID del rol: {pacienteId}");

                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al cambiar estado del paciente, el error tiene relación con la base de datos.");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_ELIMINACION);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error general al cambiar el estado del paciente");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_ELIMINACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<PacienteListarDto>> ListarPacientesPorEstadoServicioAsync(EstadoPaciente estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var pacientes = await _iPacienteRepositorio.ListarPacientesPorEstadoAsync(estado);
                if (pacientes == null || pacientes.Count == 0)
                {
                    _logger.LogInformation("No se encontraron pacientes por el estado elegido.");
                    throw new ArgumentException(ExcepcionPaciente.ERROR_DE_VISUALIZACION);
                }
                var listaPacienteDto = pacientes.Select(c => new PacienteListarDto
                {
                    PacienteId = c.PacienteID,
                    Paterno = c.Paterno,
                    Materno = c.Materno,
                    Nombres = c.Nombres,
                    // El TipoDocumento en el DTO es el ID (int), se mapea desde la entidad.
                    NumeroDocumento = c.NumeroDocumento,
                    Sexo = c.Sexo,
                    NumeroHistoriaClinica = c.NumeroHistoriaClinica,
                    FechaNacimiento = c.FechaNacimiento,
                    Telefono = c.Telefono,
                    DivisionTerritorial = c.DivisionTerritorial.Nombre,
                    Tipo = c.DivisionTerritorial.Tipo,
                    TipoDocumento = c.TipoDocumento.Descripcion,
                    Direccion = c.Direccion

                }).ToList();
                return listaPacienteDto;
            }
            catch (SqlException SqlEx)
            {
                _logger.LogError(SqlEx, "Error al listar los pacientes, el error tiene relación con la base de datos.");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_VISUALIZACION);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar los pacientes");
                throw new ExcepcionPaciente(ExcepcionPaciente.ERROR_DE_VISUALIZACION);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task RegistrarResponsablePacienteAsync(RegistrarResponsablePacienteDto dto)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Registrando responsable para el paciente {PacienteId} con usuario responsable {UsuarioId}", dto.PacienteACargoId, dto.ResponsableUsuarioId);

                // 1. Lógica de negocio: Por ejemplo, verificar que el Usuario Responsable 
                // no sea el mismo que el Paciente a cargo (si su PacienteID es el mismo)

                // 2. Persistencia
                await _iPacienteRepositorio.RegistrarResponsablePacienteAsync(
                    dto.ResponsableUsuarioId,
                    dto.PacienteACargoId,
                    dto.Parentesco
                );
            }
            // Capturamos el error de negocio específico lanzado por el SP (ej. 50005: Duplicidad)
            catch (SqlException sqlEx) when (sqlEx.Number >= 50005 && sqlEx.Number <= 50007)
            {
                _logger.LogWarning("Error de negocio (DB THROW) al registrar responsable: {Message}", sqlEx.Message);
                // Relanzamos con el mensaje del THROW del SP
                throw new ExcepcionPaciente(sqlEx.Message, sqlEx);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error de base de datos al registrar responsable.");
                throw new ExcepcionPaciente("Error de base de datos al registrar la relación de responsabilidad.", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al registrar responsable.");
                throw new ExcepcionPaciente("Error general al registrar la relación de responsabilidad.", ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
