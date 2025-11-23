using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Ruta base: /api/DoctorConsultorioHorario
    public class DoctorConsultorioHorarioController(GestionarDoctorConsultorioHorario gestionarDoctorConsultorioHorario) : ControllerBase
    {
        private readonly GestionarDoctorConsultorioHorario _gestionarDoctorConsultorioHorario = gestionarDoctorConsultorioHorario;

        // ----------------------------------------------------------------------
        // 1. C R E A R   A S I G N A C I Ó N   (POST)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Crea una nueva asignación de Doctor-Consultorio-Horario, verificando la unicidad.
        /// </summary>
        [HttpPost()] // POST /api/DoctorConsultorioHorario
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CrearAsignacion([FromBody] DCHCrearDto dtoCrear)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var id = await _gestionarDoctorConsultorioHorario.CrearAsignacionAsync(dtoCrear);

                return CreatedAtAction(
                    nameof(BuscarAsignaciones),
                    new { doctorConsultorioHorarioID = id },
                    new { success = true, Message = "Asignación creada con éxito.", id }
                );
            }
            catch (ExcepcionDoctorConsultorioHorario ex)
            {
                // 409 Conflict para errores de duplicidad/unicidad
                if (ex.Message == ExcepcionDoctorConsultorioHorario.ERROR_DUPLICIDAD_ASIGNACION)
                {
                    return Conflict(new { success = false, mensaje = ex.Message });
                }
                // 400 Bad Request para errores de validación de negocio (ej. HorarioID inválido)
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { success = false, mensaje = "Error interno del servidor al crear la asignación." });
            }
        }

        // ----------------------------------------------------------------------
        // 2. E D I T A R   A S I G N A C I Ó N   (PATCH)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Edita el ConsultorioID y HorarioID de una asignación existente.
        /// </summary>
        [HttpPatch("{id}")] // PATCH /api/DoctorConsultorioHorario/{id}
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EditarAsignacion(int id, [FromBody] DCHEditarDto dtoEditar)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            dtoEditar.DoctorConsultorioHorarioID = id;

            try
            {
                await _gestionarDoctorConsultorioHorario.EditarAsignacionAsync(dtoEditar);
                return Ok(new { success = true, mensaje = "Asignación editada con éxito." });
            }
            catch (ExcepcionDoctorConsultorioHorario ex)
            {
                // Si el ID no existe
                if (ex.Message == ExcepcionDoctorConsultorioHorario.ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }
                // Otros errores de edición (ej. intenta cambiar a una asignación duplicada)
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { success = false, mensaje = "Error interno del servidor al editar la asignación." });
            }
        }

        // ----------------------------------------------------------------------
        // 3. C A M B I A R   E S T A D O   (PATCH específico)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Cambia el estado (Activo/Inactivo) de una asignación.
        /// </summary>
        [HttpPatch("{id}/estado/{estado:int}")] // PATCH /api/DoctorConsultorioHorario/{id}/estado/31
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CambiarEstado(int id, int estado)
        {
            if (!Enum.IsDefined(typeof(EstadoGeneral), estado))
            {
                return BadRequest(new { success = false, mensaje = "El estado proporcionado no es válido." });
            }

            try
            {
                await _gestionarDoctorConsultorioHorario.CambiarEstadoAsignacionAsync(id, (EstadoGeneral)estado);
                return Ok(new { success = true, mensaje = "Estado de la asignación cambiado con éxito." });
            }
            catch (ExcepcionDoctorConsultorioHorario ex)
            {
                if (ex.Message == ExcepcionDoctorConsultorioHorario.ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { success = false, mensaje = "Error interno del servidor al cambiar el estado." });
            }
        }

        // ----------------------------------------------------------------------
        // 4. B U S C A R   A S I G N A C I O N E S   (GET con filtros)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Busca asignaciones aplicando varios filtros combinados (ID, Doctor, Consultorio, Horario, Estado).
        /// </summary>
        [HttpGet("buscar")] // GET /api/DoctorConsultorioHorario/buscar
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<DCHAsignacionDto>))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BuscarAsignaciones(
            [FromQuery] int? doctorConsultorioHorarioID = null,
            [FromQuery] int? doctorID = null,
            [FromQuery] int? consultorioID = null,
            [FromQuery] int? horarioID = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var asignaciones = await _gestionarDoctorConsultorioHorario.BuscarAsignacionesAsync(
                    doctorConsultorioHorarioID, doctorID, consultorioID, horarioID, estado);

                return Ok(asignaciones);
            }
            catch (ExcepcionDoctorConsultorioHorario ex)
            {
                if (ex.Message == ExcepcionDoctorConsultorioHorario.ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO)
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { Error = "Error interno del servidor." });
            }
        }

        // ----------------------------------------------------------------------
        // 5. L I S T A R   P O R   P E R I O D O   Y   E S T A D O   (GET)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Lista asignaciones filtradas por Periodo y Estado.
        /// </summary>
        [HttpGet("listar-por-periodo")] // GET /api/DoctorConsultorioHorario/listar-por-periodo
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<DCHAsignacionDto>))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ListarAsignacionesPorPeriodo(
            [FromQuery] int? periodoID = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var asignaciones = await _gestionarDoctorConsultorioHorario.ListarAsignacionesPorPeriodoYEstadoAsync(periodoID, estado);
                return Ok(asignaciones);
            }
            catch (ExcepcionDoctorConsultorioHorario ex)
            {
                if (ex.Message == ExcepcionDoctorConsultorioHorario.ERROR_DE_VISUALIZACION_DE_DOCTOR_CONSULTORIO_HORARIO)
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { Error = "Error interno del servidor." });
            }
        }

        // ----------------------------------------------------------------------
        // 6. L I S T A R   S L O T S   D I S P O N I B L E S   (GET de Citas)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Genera y lista los slots de cita disponibles para una especialidad, turno y fecha específica.
        /// Este es el endpoint principal para agendar citas.
        /// </summary>
        [HttpGet("slots-disponibles")] // GET /api/DoctorConsultorioHorario/slots-disponibles
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<DCHSlotCitaDto>))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ListarSlotsDisponibles(
            [FromQuery] int especialidadID,
            [FromQuery] string turno,
            [FromQuery] DateTime fechaCita,
            [FromQuery] int? doctorID = null)
        {
            if (especialidadID <= 0 || string.IsNullOrWhiteSpace(turno))
            {
                return BadRequest(new { success = false, mensaje = "La Especialidad y el Turno son campos obligatorios." });
            }

            try
            {
                var slots = await _gestionarDoctorConsultorioHorario.ListarSlotsDisponiblesParaCitaAsync(
                    especialidadID, turno, fechaCita.Date, doctorID);

                return Ok(slots);
            }
            catch (ExcepcionDoctorConsultorioHorario ex)
            {
                // ERROR_SLOTS se mapea a 404 Not Found porque no hay disponibilidad
                if (ex.Message == ExcepcionDoctorConsultorioHorario.ERROR_SLOTS)
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { Error = "Error interno del servidor." });
            }
        }
    }
}
