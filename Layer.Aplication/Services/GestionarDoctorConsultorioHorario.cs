using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using static Layer.Domain.Entities.DoctorConsultorioHorario;

namespace Layer.Aplication.Services
{
    public class GestionarDoctorConsultorioHorario(IDoctorConsultorioHorarioRepositorio iDoctorConsultorioHorarioRepositorio, IHorarioRepositorio iHorarioRepositorio, IDataAccess iDataAccess, ILogger<GestionarDoctorConsultorioHorario> logger)
    {
        private readonly IDoctorConsultorioHorarioRepositorio _iDoctorConsultorioHorarioRepositorio = iDoctorConsultorioHorarioRepositorio;
        private readonly IHorarioRepositorio _iHorarioRepositorio = iHorarioRepositorio; // <-- NUEVO CAMPO
        private readonly IDataAccess _iDataAccess = iDataAccess;
        private readonly ILogger<GestionarDoctorConsultorioHorario> _logger = logger;

        // ----------------------------------------------------------------------
        // C R E A R   A S I G N A C I Ó N
        // ----------------------------------------------------------------------

        public async Task<int> CrearAsignacionAsync(DCHCrearDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            // 1. Crear Entidad y validar dominio
            var asignacion = MapearACreacion(dto);
            asignacion.ValidacionesDoctorConsultorioHorario();

            try
            {
                // **Validación de Negocio: Verificar unicidad / duplicidad**

                // 2. OBTENER DOCTORID REAL (Implementación corregida)
                var doctorID = await ObtenerDoctorIDPorHorarioIDAsync(asignacion.Horario.HorarioID);

                // 3. VERIFICAR EXISTENCIA (El SP usa DoctorID, ConsultorioID, HorarioID)
                var existe = await _iDoctorConsultorioHorarioRepositorio.VerificarExistenciaAsync(
                    doctorID,
                    dto.ConsultorioID,
                    dto.HorarioID
                );

                if (existe)
                {
                    _logger.LogWarning("Intento de crear asignación duplicada: DoctorID: {DoctorId}, HorarioID: {HorarioId}, ConsultorioID: {ConsultorioId}", doctorID, dto.HorarioID, dto.ConsultorioID);
                    throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DUPLICIDAD_ASIGNACION);
                }

                // 4. Persistencia
                await _iDataAccess.IniciarTransaccionAsync();
                int nuevoId = await _iDoctorConsultorioHorarioRepositorio.CrearAsignacionAsync(asignacion);
                await _iDataAccess.TerminarTransaccionAsync();
                return nuevoId;
            }
            catch (ExcepcionDoctorConsultorioHorario)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                throw; // Re-lanza excepciones de negocio (ej. Horario no existe)
            }
            catch (SqlException ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error SQL al crear asignación.");
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_CREACION_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al crear asignación.");
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_CREACION_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        // ----------------------------------------------------------------------
        // E D I T A R, C A M B I A R   E S T A D O , B U S C A R , L I S T A R , ETC.
        // ----------------------------------------------------------------------

        // ******************** IMPLEMENTACIÓN DE OTROS MÉTODOS ********************
        // (Se mantienen iguales a la respuesta anterior, ya que el problema estaba solo en el Constructor/Método auxiliar)

        public async Task EditarAsignacionAsync(DCHEditarDto dto)
        {
            await _iDataAccess.AbrirConexionAsync();

            // 1. Mapeo y Validación de Dominio
            var asignacion = MapearAEdicion(dto);
            asignacion.ValidacionesDoctorConsultorioHorario();

            // 2. Validación de Existencia
            var asignacionesExistentes = await _iDoctorConsultorioHorarioRepositorio.BuscarAsignacionesAsync(dto.DoctorConsultorioHorarioID);
            if (!asignacionesExistentes.Any())
            {
                await _iDataAccess.CerrarConexionAsync();
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO);
            }

            // 3. Persistencia
            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                await _iDoctorConsultorioHorarioRepositorio.EditarAsignacionAsync(asignacion);
                await _iDataAccess.TerminarTransaccionAsync();
            }
            catch (SqlException ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error SQL al editar asignación {ID}.", dto.DoctorConsultorioHorarioID);
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_EDICION_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al editar asignación {ID}.", dto.DoctorConsultorioHorarioID);
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_EDICION_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task CambiarEstadoAsignacionAsync(int doctorConsultorioHorarioID, EstadoGeneral nuevoEstado)
        {
            await _iDataAccess.AbrirConexionAsync();

            var asignacionesExistentes = await _iDoctorConsultorioHorarioRepositorio.BuscarAsignacionesAsync(doctorConsultorioHorarioID);
            if (!asignacionesExistentes.Any())
            {
                await _iDataAccess.CerrarConexionAsync();
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO);
            }

            try
            {
                await _iDataAccess.IniciarTransaccionAsync();
                await _iDoctorConsultorioHorarioRepositorio.CambiarEstadoAsignacionAsync(doctorConsultorioHorarioID, nuevoEstado);
                await _iDataAccess.TerminarTransaccionAsync();
            }
            catch (SqlException ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error SQL al cambiar estado de asignación {ID}.", doctorConsultorioHorarioID);
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_EDICION_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            catch (Exception ex)
            {
                await _iDataAccess.CancelarTransaccionAsync();
                _logger.LogError(ex, "Error al cambiar estado de asignación {ID}.", doctorConsultorioHorarioID);
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_EDICION_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<DCHAsignacionDto>> BuscarAsignacionesAsync(
            int? doctorConsultorioHorarioID = null,
            int? doctorID = null,
            int? consultorioID = null,
            int? horarioID = null,
            EstadoGeneral? estado = null)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                var asignaciones = await _iDoctorConsultorioHorarioRepositorio.BuscarAsignacionesAsync(
                    doctorConsultorioHorarioID, doctorID, consultorioID, horarioID, estado);

                if (asignaciones == null || !asignaciones.Any())
                {
                    _logger.LogInformation("No se encontraron asignaciones con los filtros proporcionados.");
                    throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO);
                }

                return asignaciones.Select(MapearADTO);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error SQL al buscar asignaciones.");
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            catch (ExcepcionDoctorConsultorioHorario)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar asignaciones.");
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<DCHAsignacionDto>> ListarAsignacionesPorPeriodoYEstadoAsync(
            int? periodoID = null,
            EstadoGeneral? estado = null)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                var asignaciones = await _iDoctorConsultorioHorarioRepositorio.ListarPorPeriodoYEstadoAsync(periodoID, estado);

                if (asignaciones == null || !asignaciones.Any())
                {
                    _logger.LogInformation("No se encontraron asignaciones para PeriodoID: {PeriodoId} y Estado: {Estado}", periodoID, estado);
                    throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_VISUALIZACION_DE_DOCTOR_CONSULTORIO_HORARIO);
                }

                return asignaciones.Select(MapearADTO);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error SQL al listar asignaciones por período y estado.");
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_VISUALIZACION_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            catch (ExcepcionDoctorConsultorioHorario)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al listar asignaciones.");
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_DE_VISUALIZACION_DE_DOCTOR_CONSULTORIO_HORARIO, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }

        public async Task<IEnumerable<DCHSlotCitaDto>> ListarSlotsDisponiblesParaCitaAsync(
            int especialidadID,
            string turno,
            DateTime fechaCita,
            int? doctorID = null)
        {
            await _iDataAccess.AbrirConexionAsync();
            try
            {
                var slots = await _iDoctorConsultorioHorarioRepositorio.ListarSlotsDisponiblesAsync(
                    especialidadID,
                    doctorID,
                    turno,
                    fechaCita
                );

                if (slots == null || !slots.Any())
                {
                    _logger.LogInformation("No se encontraron slots disponibles para EspecialidadID: {EspecialidadId}, Turno: {Turno}, Fecha: {Fecha}", especialidadID, turno, fechaCita.ToShortDateString());
                    throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_SLOTS);
                }

                return slots.Select(MapearSlotADTO);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error SQL al buscar slots disponibles.");
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_SLOTS, ex);
            }
            catch (ExcepcionDoctorConsultorioHorario)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error general al buscar slots disponibles.");
                throw new ExcepcionDoctorConsultorioHorario(ExcepcionDoctorConsultorioHorario.ERROR_SLOTS, ex);
            }
            finally
            {
                await _iDataAccess.CerrarConexionAsync();
            }
        }


        // ----------------------------------------------------------------------
        // M É T O D O S   A U X I L I A R E S
        // ----------------------------------------------------------------------

        // Implementación REAL del método auxiliar
        private async Task<int> ObtenerDoctorIDPorHorarioIDAsync(int horarioID)
        {
            // Busca la entidad Horario por su ID
            var horarios = await _iHorarioRepositorio.BuscarHorarioAsync(horarioId: horarioID);

            var horarioEncontrado = horarios?.FirstOrDefault();

            if (horarioEncontrado == null)
            {
                // Si el horario base no existe, es un error de negocio que impide la asignación DCH
                _logger.LogError("Error de integridad de datos: HorarioID {HorarioId} no encontrado.", horarioID);
                throw new ExcepcionDoctorConsultorioHorario($"No se puede crear la asignación. El Horario base con ID {horarioID} no existe.");
            }

            // Devolvemos el ID del Doctor anidado en la entidad Horario
            return horarioEncontrado.Doctor.DoctorID;
        }

        private static DoctorConsultorioHorario MapearACreacion(DCHCrearDto dto)
        {
            return new DoctorConsultorioHorario
            {
                Consultorio = new Consultorio { ConsultorioID = dto.ConsultorioID },
                Horario = new Horario { HorarioID = dto.HorarioID },
                Estado = dto.Estado
            };
        }

        private static DoctorConsultorioHorario MapearAEdicion(DCHEditarDto dto)
        {
            return new DoctorConsultorioHorario
            {
                DoctorConsultorioHorarioID = dto.DoctorConsultorioHorarioID,
                Consultorio = new Consultorio { ConsultorioID = dto.ConsultorioID },
                Horario = new Horario { HorarioID = dto.HorarioID },
                Estado = dto.Estado
            };
        }

        private static DCHAsignacionDto MapearADTO(DoctorConsultorioHorario asignacion)
        {
            return new DCHAsignacionDto
            {
                DoctorConsultorioHorarioID = asignacion.DoctorConsultorioHorarioID,
                Estado = asignacion.Estado,

                DoctorNombreCompleto = $"{asignacion.Horario.Doctor.Nombres} {asignacion.Horario.Doctor.Paterno} {asignacion.Horario.Doctor.Materno}".Trim(),
                EspecialidadDescripcion = asignacion.Horario.Doctor.Especialidad?.Descripcion ?? string.Empty,

                ConsultorioPiso = asignacion.Consultorio.Piso,
                ConsultorioNumero = asignacion.Consultorio.Numero,

                FechaHorario = asignacion.Horario.Calendario.Fecha,
                PeriodoDescripcion = asignacion.Horario.Calendario.Periodo?.Descripcion ?? string.Empty,
                HoraInicio = asignacion.Horario.HoraInicio,
                HoraFin = asignacion.Horario.HoraFin,
                TurnoDescripcion = asignacion.Horario.TurnoConstante?.Descripcion ?? string.Empty
            };
        }

        private static DCHSlotCitaDto MapearSlotADTO(SlotHorarioDisponible slot)
        {
            return new DCHSlotCitaDto
            {
                DoctorConsultorioHorarioID = slot.DoctorConsultorioHorarioID,
                DoctorNombreCompleto = $"{slot.DoctorNombres} {slot.DoctorPaterno}".Trim(),
                ConsultorioPiso = slot.ConsultorioPiso,
                ConsultorioNumero = slot.ConsultorioNumero,
                HoraInicioSlot = slot.HoraInicioSlot,
                HoraFinSlot = slot.HoraFinSlot
            };
        }
    }
}
