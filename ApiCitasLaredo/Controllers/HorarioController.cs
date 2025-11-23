using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Convención común
    public class HorarioController(GestionarHorario gestionarHorario) : ControllerBase
    {
        private readonly GestionarHorario _gestionarHorario = gestionarHorario;

        // ----------------------------------------------------------------------
        // C R E A R   (POST)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Crea un nuevo horario, verificando la unicidad y solapamiento.
        /// </summary>
        [HttpPost] // Simplificamos la ruta a solo POST /api/Horario
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CrearHorario([FromBody] HorarioCrearDto dtoHorarioCrear)
        {
            // La validación ModelState (DataAnnotations) se maneja automáticamente por ASP.NET Core
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var id = await _gestionarHorario.CrearHorarioServicioAsync(dtoHorarioCrear);

                // Retorna 201 Created, apuntando al método de búsqueda con el nuevo ID
                return CreatedAtAction(
                    nameof(BuscarHorario),
                    new { horarioId = id },
                    new
                    {
                        success = true,
                        Message = "Horario creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionHorario ex)
            {
                // Conflict (409) para errores de duplicación (traslape)
                if (ex.Message.Contains("traslapa"))
                {
                    return Conflict(new { success = false, mensaje = ex.Message });
                }
                // Bad Request (400) para errores de validación de negocio no manejados por ModelState
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                // Error 500 para cualquier otro error del servidor o infraestructura
                return StatusCode((int)HttpStatusCode.InternalServerError, new { success = false, mensaje = "Error interno del servidor.", Detalle = ex.Message });
            }
        }

        // ----------------------------------------------------------------------
        // C R E A R   (POST)  -  MULTIPLES HORARIOS
        // ----------------------------------------------------------------------

        /// <summary>
        /// Crea múltiples horarios para un doctor, validando reglas internas.
        /// </summary>
        [HttpPost("crearHorarioLista")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CrearHorarioLista([FromBody] HorarioCrearListaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var creado = await _gestionarHorario.CrearHorarioFullServicioAsync(dto);

                if (!creado)
                {
                    return BadRequest(new
                    {
                        success = false,
                        mensaje = "No se pudieron crear los horarios."
                    });
                }

                return Ok();
            }
            catch (ExcepcionHorario ex)
            {
                if (ex.Message.Contains("traslapa") || ex.Message.Contains("duplicado"))
                {
                    return Conflict(new { success = false, mensaje = ex.Message });
                }

                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        success = false,
                        mensaje = "Error interno del servidor.",
                        detalle = ex.Message
                    });
            }
        }


        // ----------------------------------------------------------------------
        // E D I T A R   (PATCH)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Edita un horario existente.
        /// </summary>
        [HttpPatch("{id}")] // PATCH /api/Horario/{id}
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EditarHorario(int id, [FromBody] HorarioEditarDto dtoHorarioEditar)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Forzamos el ID del DTO con el ID de la URL
            dtoHorarioEditar.HorarioID = id;

            try
            {
                await _gestionarHorario.EditarHorarioServicioAsync(dtoHorarioEditar);
                return Ok(new { success = true, mensaje = "Horario editado con éxito." });
            }
            catch (ExcepcionHorario ex)
            {
                // Si el servicio lanza el error de búsqueda, devolvemos 404
                if (ex.Message.Contains("No se encontró ningún horario"))
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }
                // Otros errores (traslape, validación) devuelven 400
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        // ----------------------------------------------------------------------
        // B U S C A R   (GET con filtros)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Busca horarios aplicando uno o más filtros combinados.
        /// </summary>
        [HttpGet("buscar")] // GET /api/Horario/buscar
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<HorarioDTO>))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BuscarHorario(
            [FromQuery] int? horarioId = null,
            [FromQuery] int? turnoConstanteId = null,
            [FromQuery] string? doctorNombreCompleto = null,
            [FromQuery] DateTime? fecha = null)
        {
            try
            {
                // Llamada al servicio con la firma más reciente (el servicio maneja los nulos)
                var horarios = await _gestionarHorario.BuscarHorarioServicioAsync(
                    horarioId,
                    turnoConstanteId,
                    doctorNombreCompleto,
                    fecha
                );
                return Ok(horarios);
            }
            catch (ExcepcionHorario ex)
            {
                // Errores de "No Encontrado" (404 Not Found)
                string[] notFoundMessages = new[]
                {
                    ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO,
                    "No se encontró ningún horario" // Mensaje específico para el ID
                };

                if (notFoundMessages.Any(msg => ex.Message.Contains(msg)))
                {
                    return NotFound(new { Error = ex.Message });
                }

                // Otros errores de validación de búsqueda o conflicto
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { Error = "Error interno del servidor." });
            }
        }

        // ----------------------------------------------------------------------
        // L I S T A R   (GET todos)
        // ----------------------------------------------------------------------

        /// <summary>
        /// Lista todos los horarios existentes.
        /// </summary>
        [HttpGet] // GET /api/Horario
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<HorarioDTO>))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ListarHorarios()
        {
            try
            {
                var horarios = await _gestionarHorario.ListarHorarioServicioAsync();
                return Ok(horarios);
            }
            catch (ExcepcionHorario ex)
            {
                // Si el servicio indica que no hay nada para visualizar, devolvemos 404
                if (ex.Message == ExcepcionHorario.ERROR_DE_VISUALIZACION_HORARIO)
                {
                    return NotFound(new { Error = ex.Message });
                }
                // Si es otro error de negocio (p. ej., fallo de conexión), devolvemos 400
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("buscarHorarioPorFiltro")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IEnumerable<HorarioFiltroDto>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> BuscarHorarioPorFiltro(
            [FromQuery] int? horarioId = null,
            [FromQuery] string? doctorBusqueda = null,
            [FromQuery] DateTime? fecha = null,
            [FromQuery] int? especialidadId = null)
        {
            try
            {
                // Llamada al servicio de la Capa 2
                var resultados = await _gestionarHorario.BuscarHorarioPorFiltroServicioAsync(
                    horarioId,
                    doctorBusqueda,
                    fecha,
                    especialidadId
                );
                return Ok(resultados);
            }
            catch (ExcepcionHorario ex)
            {
                // 404 Not Found si no se encontraron resultados (ERROR_DE_BUSQUEDA)
                if (ex.Message.Contains(ExcepcionHorario.ERROR_DE_BUSQUEDA_HORARIO))
                {
                    return NotFound(new { Error = ex.Message });
                }
                // 400 Bad Request para errores de validación o lógica de negocio
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                // 500 Internal Server Error
                return StatusCode(500, new { Error = "Error interno del servidor al buscar horarios.", Detalle = ex.Message });
            }
        }
    }
}