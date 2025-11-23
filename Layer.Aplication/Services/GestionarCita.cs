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
    public class GestionarCita(ICitaRepositorio iCitaRepositorio, IPacienteRepositorio iPacienteRepositorio, IDataAccess iDataAccess, ILogger<GestionarCita> logger)
    {
        private readonly ICitaRepositorio _iCitaRepositorio = iCitaRepositorio;
        private readonly IPacienteRepositorio _iPacienteRepositorio = iPacienteRepositorio;
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarCita> _logger = logger;

        public async Task<string> CrearCitaServicioAsync(CitaReservarSlotDto citaReservarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            var citaExistente = await _iCitaRepositorio.VerificarSiCitaExisteAsync(citaReservarDto.DoctorConsultorioHorarioId, citaReservarDto.FechaCita, citaReservarDto.HoraInicio, citaReservarDto.HoraFin);
            if (citaExistente)
            {
                _logger.LogWarning("Ya existe una cita para el doctor en el consultorio y horario especificado.");
                throw new ExcepcionCita($"{ExcepcionCita.ERROR_DE_DUPLICACION_DE_CITA}");
            }

            bool dentroDeRango = await _iCitaRepositorio.VerificarRangoHorarioDoctorAsync(
                citaReservarDto.DoctorConsultorioHorarioId,
                citaReservarDto.HoraInicio,
                citaReservarDto.HoraFin
            );

            if (!dentroDeRango)
            {
                _logger.LogWarning("La cita solicitada ({Inicio} - {Fin}) está fuera del horario disponible del doctor.", citaReservarDto.HoraInicio, citaReservarDto.HoraFin);
                throw new ExcepcionCita(ExcepcionCita.ERROR_FUERA_DE_HORARIO); // Asuma esta constante
            }
            var cita = new Cita
            {
                DoctorConsultorioHorarioID = citaReservarDto.DoctorConsultorioHorarioId,
                DetalleCita = new DetalleCita { Paciente = new Paciente { PacienteID = citaReservarDto.PacienteId } },
                DoctorConsultorioHorario = new DoctorConsultorioHorario { DoctorConsultorioHorarioID = citaReservarDto.DoctorConsultorioHorarioId },
                FechaCita = citaReservarDto.FechaCita,
                HoraInicio = citaReservarDto.HoraInicio,
                HoraFin = citaReservarDto.HoraFin,
            };
            cita.ValidacionesCita();

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                var codigoTicket = await _iCitaRepositorio.CrearCitaAsync(cita);
                _logger.LogInformation($"Creando cita con DoctorConsultorioHorarioID = {cita.DoctorConsultorioHorarioID}");
                await _iDataAccess.TerminarTransaccionAsync();
                return codigoTicket;
            }
            catch (SqlException SqlEx)
            {
                Console.WriteLine(SqlEx);
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al crear la cita en la base de datos.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_CREACION_CITA);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error inesperado al crear la cita.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_CREACION_CITA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
        public async Task<decimal> ConfirmarPagoCitaServicioAsync(CitaConfirmarPagoDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            try
            {
                // 1. Buscar la Cita Pendiente por Código de Ticket
                var citas = await _iCitaRepositorio.BuscarCitasPorTicketAsync(dto.CodigoTicket);
                var citaUnica = citas?.FirstOrDefault();

                // Validación de existencia y estado (código anterior)
                if (citaUnica == null)
                {
                    throw new ExcepcionCita($"Cita no encontrada para el código de ticket {dto.CodigoTicket}.");
                }
                // ---------------------------------------------------------------------------------------
                // LÓGICA CORREGIDA: Bloquear la confirmación de pago SOLO si la cita ya está en un estado final.
                // Esto permite estados intermedios (41 Pendiente, 46, 44 Reprogramada) que son pagables.
                // ---------------------------------------------------------------------------------------
                var estadosBloqueantesParaPago = new List<EstadoCita>
                {
                    EstadoCita.Pendiente,    //41
                    EstadoCita.Finalizada,   // 42
                    EstadoCita.Cancelada,    // 43
                    EstadoCita.Reprogramada, // 44
                    EstadoCita.NoAsistio     // 45
                };

                if (estadosBloqueantesParaPago.Contains(citaUnica.Estado))
                {
                    // El mensaje de error ahora es más preciso
                    throw new ExcepcionCita($"La cita con código {dto.CodigoTicket} está en un estado final y no es elegible para confirmación de pago (Estado: {citaUnica.Estado}).");
                }

                // 2. CALCULAR EL MONTO FINAL
                // ha sido refactorizado para devolver una tupla (MontoEspecialidad, DescuentoPorcentaje)
                // en lugar de calcular y devolver el MontoTotal.

                var (montoEspecialidad, descuentoPorcentaje) = await _iCitaRepositorio.CalcularMontoCitaAsync(
                    citaUnica.DoctorConsultorioHorarioID,
                    dto.TipoConsultaId
                );

                // LÓGICA DE CÁLCULO EN C#: MontoTotal = MontoEspecialidad - (MontoEspecialidad * (DescuentoPorcentaje / 100))
                // Se utiliza '100m' para asegurar la división decimal.
                _logger.LogInformation($"{montoEspecialidad} - {descuentoPorcentaje}");
                decimal montoCalculado = montoEspecialidad - (montoEspecialidad * (descuentoPorcentaje / 100m));

                // LOGGING MEJORADO PARA DEPURACIÓN (debugging)
                // Esto imprimirá los 3 valores en la consola/logs, permitiendo verificar MontoEspecialidad y DescuentoPorcentaje.
                _logger.LogInformation("Cálculo de Monto para Ticket {Ticket}: Monto Base: {MontoEspecialidad}, Descuento Pct: {DescuentoPorcentaje}%. Monto Total Calculado: {Monto}",
                    dto.CodigoTicket,
                    montoEspecialidad,
                    descuentoPorcentaje,
                    montoCalculado);

                // 3. Persistencia con transacción y LLAMADA CORREGIDA
                await _iDataAccess.IniciarTransaccionAsync();

                // CORRECCIÓN CLAVE: Pasamos los 4 argumentos primitivos que el repositorio espera.
                await _iCitaRepositorio.EditarCitaPagoAsync(
                    dto.CodigoTicket,
                    dto.TipoConsultaId,
                    dto.MotivoConsultaId,
                    montoCalculado // Usamos el valor calculado
                );
                await _iDataAccess.TerminarTransaccionAsync();

                return montoCalculado;
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al confirmar pago de cita con ticket {Ticket}", dto.CodigoTicket);
                throw new ExcepcionCita("Error al confirmar el pago y actualizar la cita.", ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<CitaBuscarDto>> BuscarCitasServicioAsync(int? citaId = null, string? codigoTicket = null, DateTime? fechaCita = null, DateTime? fechaInicio = null, DateTime? fechaFin = null, EstadoCita? estado = null)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                _logger.LogInformation("Buscando citas con filtros completos...");

                // 1. BÚSQUEDA PRIMARIA: Con todos los filtros combinados (incluyendo rango de fechas)
                // Se asume la existencia de ICitaRepositorio.BuscarCitasAsync que maneja los 6 parámetros
                var citas = await _iCitaRepositorio.BuscarCitasAsync(citaId, codigoTicket, fechaCita, fechaInicio, fechaFin, estado);

                if (citas != null && citas.Any())
                {
                    // Mapeo y retorno de resultados de la Búsqueda Primaria
                    var buscarCitasDto = citas.Select(c => new CitaBuscarDto
                    {
                        CitaID = c.CitaID,
                        CodigoTicket = c.CodigoTicket,
                        // Asumiendo que DetalleCita y sus subpropiedades son cargadas por el repositorio
                        PacienteNombre = c.DetalleCita.Paciente.Nombres,
                        PacientePaterno = c.DetalleCita.Paciente.Paterno,
                        PacienteMaterno = c.DetalleCita.Paciente.Materno,
                        FechaCita = c.FechaCita,
                        HoraInicio = c.HoraInicio,
                        HoraFin = c.HoraFin,
                        // Asumiendo que DoctorConsultorioHorario y sus subpropiedades son cargadas
                        DoctorNombre = c.DoctorConsultorioHorario.Doctor.Nombres,
                        DoctorPaterno = c.DoctorConsultorioHorario.Doctor.Paterno,
                        DoctorMaterno = c.DoctorConsultorioHorario.Doctor.Materno,
                        Especialidad = c.DoctorConsultorioHorario.Doctor.Especialidad.Descripcion,
                        ConsultorioPiso = c.DoctorConsultorioHorario.Consultorio.Piso,
                        ConsultorioNumero = c.DoctorConsultorioHorario.Consultorio.Numero,
                        MotivoConsulta = c.MotivoConsulta.Descripcion,
                        TipoConsulta = c.TipoConsulta.Descripcion,
                        MontoTotal = c.MontoTotal,
                        Estado = (int)c.Estado
                    }).ToList();
                    return buscarCitasDto;
                }

                // --- INICIO DEL DIAGNÓSTICO DE CONFLICTOS (Si la Búsqueda Primaria falló) ---

                // 2. CASO 1: CitaId está presente. Verificamos si existe SÓLO por ID.
                if (citaId.HasValue)
                {
                    // Búsqueda solo por ID. Todos los demás filtros son NULL.
                    var citaSoloId = await _iCitaRepositorio.BuscarCitasAsync(citaId.Value, null, null, null, null, null);
                    var citaUnica = citaSoloId?.FirstOrDefault();

                    if (citaUnica != null)
                    {
                        // Conflicto 2a: ID vs CodigoTicket
                        if (!string.IsNullOrEmpty(codigoTicket) && !citaUnica.CodigoTicket.Equals(codigoTicket, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning($"El ID {citaId.Value} existe, pero el Código de Ticket proporcionado '{codigoTicket}' no coincide.");
                            throw new ExcepcionCita(ExcepcionCita.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CITA);
                        }

                        // Conflicto 2b: ID vs FechaCita (verificación estricta de fecha exacta, si se proporcionó)
                        if (fechaCita.HasValue && citaUnica.FechaCita.Date != fechaCita.Value.Date)
                        {
                            _logger.LogWarning($"El ID {citaId.Value} existe, pero la Fecha de Cita proporcionada '{fechaCita.Value.Date}' no coincide.");
                            throw new ExcepcionCita(ExcepcionCita.ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CITA);
                        }

                        // Conflicto 2c: ID vs Estado
                        if (estado.HasValue && citaUnica.Estado != estado.Value)
                        {
                            _logger.LogWarning($"El ID {citaId.Value} existe, pero el estado proporcionado '{estado.Value}' no coincide con su estado real '{citaUnica.Estado}'.");
                            throw new ExcepcionCita(ExcepcionCita.ERROR_DE_ID_Y_ESTADO_ASOCIADO_CITA);
                        }

                        // Si no hay conflictos, mapeamos y retornamos el resultado (la cita soloId)
                        var buscarCitasDto = citaSoloId.Select(c => new CitaBuscarDto
                        {
                            CitaID = c.CitaID,
                            CodigoTicket = c.CodigoTicket,
                            PacienteNombre = c.DetalleCita.Paciente.Nombres,
                            PacientePaterno = c.DetalleCita.Paciente.Paterno,
                            PacienteMaterno = c.DetalleCita.Paciente.Materno,
                            FechaCita = c.FechaCita,
                            HoraInicio = c.HoraInicio,
                            HoraFin = c.HoraFin,
                            DoctorNombre = c.DoctorConsultorioHorario.Doctor.Nombres,
                            DoctorPaterno = c.DoctorConsultorioHorario.Doctor.Paterno,
                            DoctorMaterno = c.DoctorConsultorioHorario.Doctor.Materno,
                            Especialidad = c.DoctorConsultorioHorario.Doctor.Especialidad.Descripcion,
                            ConsultorioPiso = c.DoctorConsultorioHorario.Consultorio.Piso,
                            ConsultorioNumero = c.DoctorConsultorioHorario.Consultorio.Numero,
                            MotivoConsulta = c.MotivoConsulta.Descripcion,
                            TipoConsulta = c.TipoConsulta.Descripcion,
                            MontoTotal = c.MontoTotal,
                            Estado = (int)c.Estado
                        }).ToList();
                        return buscarCitasDto;
                    }
                }

                // 3. FALLBACK: Si no se encontró nada en las búsquedas
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_BUSQUEDA_CITA);
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al buscar la cita, el error tiene relación con la base de datos.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_BUSQUEDA_CITA, sqlEx);
            }
            catch (ExcepcionCita)
            {
                // Relanza las excepciones de negocio generadas en el mismo método
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar la cita.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_BUSQUEDA_CITA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> EditarCitaServicioAsync(CitaEditarDto citaEditarDto)
        {
            await _iDataAccess.AbrirConexionAsync();
            var citaExistente = await _iCitaRepositorio.BuscarCitasAsync(citaEditarDto.CitaId);
            var citaUnica = citaExistente?.FirstOrDefault();

            if (citaUnica == null)
            {
                _logger.LogWarning($"Cita con ID {citaEditarDto.CitaId} no encontrada para edición.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_BUSQUEDA_CITA);
            }

            var cita = new Cita
            {
                CitaID = citaEditarDto.CitaId,

                // CORRECCIÓN: Asignar explícitamente los IDs primitivos del DTO
                DoctorConsultorioHorarioID = citaEditarDto.DoctorConsultorioHorarioId,
                TipoConsultaID = citaEditarDto.TipoConsultaId,
                MotivoConsultaID = citaEditarDto.MotivoConsultaId,

                // Mantener las propiedades de navegación para la validación (si es necesario)
                DoctorConsultorioHorario = new DoctorConsultorioHorario { DoctorConsultorioHorarioID = citaEditarDto.DoctorConsultorioHorarioId },
                TipoConsulta = new TipoConsulta { TipoConsultaID = citaEditarDto.TipoConsultaId },
                MotivoConsulta = new MotivoConsulta { MotivoConsultaID = citaEditarDto.MotivoConsultaId },

                FechaCita = citaEditarDto.FechaCita,
                CodigoTicket = citaUnica.CodigoTicket,
                HoraInicio = citaEditarDto.HoraInicio,
                HoraFin = citaEditarDto.HoraFin,
                MontoTotal = citaUnica.MontoTotal,
                Estado = citaUnica.Estado
            };
            cita.ValidacionesCita();
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                await _iCitaRepositorio.EditarCitaAsync(cita);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException SqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(SqlEx, "Error al editar la cita en la base de datos.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_EDICION_CITA);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error inesperado al editar la cita.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_EDICION_CITA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> CambiarEstadoCitaServicioAsync(int citaId, EstadoCita estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                await _iDataAccess.IniciarTransaccionAsync();
                await _iCitaRepositorio.CambiarEstadoCitaAsync(citaId, estado);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException sqlEx)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(sqlEx, "Error al cancelar la cita en la base de datos.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_ELIMINACION_CITA, sqlEx);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error inesperado al cancelar la cita.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_ELIMINACION_CITA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<CitaListarDto>> ListarCitaPorEstadoServicioAsync(EstadoCita estado)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var citas = await _iCitaRepositorio.ListarCitasPorEstadoAsync(estado);
                if (citas == null || citas.Count == 0)
                {
                    _logger.LogInformation("No se encontraron citas por el estado elegido.");
                    throw new ExcepcionCita(ExcepcionCita.ERROR_DE_VISUALIZACION_CITA);
                }
                var listaCitasDto = citas.Select(c => new CitaListarDto
                {
                    CitaID = c.CitaID,
                    CodigoTicket = c.CodigoTicket,
                    PacienteNombre = c.DetalleCita.Paciente.Nombres,
                    PacientePaterno = c.DetalleCita.Paciente.Paterno,
                    PacienteMaterno = c.DetalleCita.Paciente.Materno,
                    FechaCita = c.FechaCita,
                    HoraInicio = c.HoraInicio,
                    HoraFin = c.HoraInicio,
                    DoctorNombre = c.DoctorConsultorioHorario.Doctor.Nombres,
                    DoctorPaterno = c.DoctorConsultorioHorario.Doctor.Paterno,
                    DoctorMaterno = c.DoctorConsultorioHorario.Doctor.Materno,
                    Especialidad = c.DoctorConsultorioHorario.Doctor.Especialidad.Descripcion,
                    ConsultorioPiso = c.DoctorConsultorioHorario.Consultorio.Piso,
                    ConsultorioNumero = c.DoctorConsultorioHorario.Consultorio.Numero,
                    MotivoConsulta = c.MotivoConsulta.Descripcion,
                    TipoConsulta = c.TipoConsulta.Descripcion,
                    MontoTotal = c.MontoTotal,
                }).ToList();
                return listaCitasDto;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al listar las citas reservadas en la base de datos.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_BUSQUEDA_CITA, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al listar las citas reservadas.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_BUSQUEDA_CITA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<List<CitaListarPorUsuarioDto>> ListarCitasPorUsuarioAsync(int usuarioId)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                var citas = await _iCitaRepositorio.ListarCitasPorUsuarioAsync(usuarioId);
                if (citas == null || citas.Count == 0)
                {
                    _logger.LogInformation("No se encontraron citas por el estado elegido.");
                    throw new ExcepcionCita(ExcepcionCita.ERROR_DE_VISUALIZACION_CITA);
                }
                var listaCitasDto = citas.Select(c => new CitaListarPorUsuarioDto
                {
                    CitaID = c.CitaID,
                    CodigoTicket = c.CodigoTicket,
                    PacienteNombre = c.DetalleCita.Paciente.Nombres,
                    PacientePaterno = c.DetalleCita.Paciente.Paterno,
                    PacienteMaterno = c.DetalleCita.Paciente.Materno,
                    FechaCita = c.FechaCita,
                    HoraInicio = c.HoraInicio,
                    HoraFin = c.HoraFin,
                    DoctorNombre = c.DoctorConsultorioHorario.Doctor.Nombres,
                    DoctorPaterno = c.DoctorConsultorioHorario.Doctor.Paterno,
                    DoctorMaterno = c.DoctorConsultorioHorario.Doctor.Materno,
                    Especialidad = c.DoctorConsultorioHorario.Doctor.Especialidad.Descripcion,
                    ConsultorioPiso = c.DoctorConsultorioHorario.Consultorio.Piso,
                    ConsultorioNumero = c.DoctorConsultorioHorario.Consultorio.Numero,
                    Estado = (int)c.Estado

                }).ToList();
                return listaCitasDto;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error al listar las citas reservadas en la base de datos.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_BUSQUEDA_CITA, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al listar las citas reservadas.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_BUSQUEDA_CITA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<bool> AnularCitaAsync(string codigoTicket)
        {
            try
            {
                await _iDataAccess.AbrirConexionAsync();
                await _iDataAccess.IniciarTransaccionAsync();
                await _iCitaRepositorio.AnularCitaAsync(codigoTicket);
                await _iDataAccess.TerminarTransaccionAsync();
                return true;
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 50002 || sqlEx.Number == 50001 || sqlEx.Number == 50003)
                {
                    throw new ExcepcionCita(sqlEx.Message, sqlEx);
                }
                _logger.LogError(sqlEx, "Error al cancelar la cita en la base de datos.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_ELIMINACION_CITA, sqlEx);
            }
            catch (Exception ex)
            {
                // ... (Manejo de otras excepciones generales) ...
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error inesperado al cancelar la cita.");
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_ELIMINACION_CITA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<CitasPacienteUsuarioDto>> ListarCitasDeUsuarioYDependientesAsync(int usuarioActualID)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                _logger.LogInformation("Listando citas para el UsuarioID: {UsuarioID}", usuarioActualID);

                // 1. Llamar al repositorio (Asumo que devuelve CitaDetalleDTO o similar)
                // Usaré 'var' para no forzar el tipo devuelto por el repositorio
                var citasDelRepo = await _iCitaRepositorio.ListarCitasUsuarioYResponsableAsync(usuarioActualID);

                if (citasDelRepo == null || !citasDelRepo.Any())
                {
                    _logger.LogInformation("No se encontraron citas para el UsuarioID: {UsuarioID}", usuarioActualID);
                    return Enumerable.Empty<CitasPacienteUsuarioDto>();
                }
                var citasMapeadas = citasDelRepo.Select(c => new CitasPacienteUsuarioDto
                {
                    CitaID = c.CitaID,
                    CodigoTicket = c.CodigoTicket,
                    FechaCita = c.FechaCita,
                    HoraInicio = c.HoraInicio,
                    HoraFin = c.HoraFin,
                    Estado = c.Estado,
                    PacienteNombreCompleto = c.PacienteNombreCompleto,
                    RolEnCita = c.RolEnCita,
                    DoctorNombreCompleto = c.DoctorNombreCompleto,
                    Especialidad = c.Especialidad,
                    ConsultorioPiso = c.ConsultorioPiso,
                    ConsultorioNumero = c.ConsultorioNumero
                }).ToList();

                return citasMapeadas;
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error de SQL al listar citas para el UsuarioID: {UsuarioID}", usuarioActualID);
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_VISUALIZACION_CITA, sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar citas para el UsuarioID: {UsuarioID}", usuarioActualID);
                throw new ExcepcionCita(ExcepcionCita.ERROR_DE_VISUALIZACION_CITA, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }
    }
}
