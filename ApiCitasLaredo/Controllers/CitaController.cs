using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CitaController(GestionarCita gestionarCita) : ControllerBase
    {
        private readonly GestionarCita _gestionarCita = gestionarCita;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarCitas(
            [FromQuery] int? citaId = null,
            [FromQuery] string? codigoTicket = null,
            [FromQuery] DateTime? fechaCita = null,
            [FromQuery] DateTime? fechaInicio = null,
            [FromQuery] DateTime? fechaFin = null,
            [FromQuery] EstadoCita? estado = null)

        {
            try
            {
                var cita = await _gestionarCita.BuscarCitasServicioAsync(citaId, codigoTicket, fechaCita, fechaInicio, fechaFin, estado);
                return Ok(cita);
            }
            catch (ExcepcionCita ex)
            {
                // 1. Errores de "No Encontrado" (404 Not Found)
                string[] notFoundMessages = new[]
                {
                    ExcepcionCita.ERROR_DE_BUSQUEDA_CITA,
                    ExcepcionCita.ERROR_DE_VISUALIZACION_CITA
                };

                if (notFoundMessages.Contains(ex.Message))
                {
                    return NotFound(new { Error = ex.Message });
                }

                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        // En ApiCitasLaredo/Controllers/CitaController.cs

        [HttpPost("crear")]
        public async Task<IActionResult> CrearCita([FromBody] CitaReservarSlotDto citaReservarDto)
        {
            try
            {
                var id = await _gestionarCita.CrearCitaServicioAsync(citaReservarDto);

                return CreatedAtAction(
                    nameof(BuscarCitas),
                    new { citaId = id },
                    new { success = true, message = "Cita creada con éxito", codigoTicket = id }
                );
            }
            catch (ExcepcionCita ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message });
            }
        }

        /// <summary>
        /// Confirma el pago de una cita pendiente, calcula el monto final y actualiza la información.
        /// </summary>
        /// <param name="dto">Contiene el código de ticket, TipoConsultaId y MotivoConsultaId.</param>
        /// <returns>El monto total calculado de la cita.</returns>
        [HttpPost("confirmar-pago")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(decimal))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ConfirmarPago([FromBody] CitaConfirmarPagoDto dto)
        {
            // El manejo de excepciones (como ExcepcionCita para la no existencia o estado incorrecto)
            // se asume que es manejado por el middleware ManejoErrores.cs
            // o se relanza directamente a través del servicio GestionarCita.

            var montoCalculado = await _gestionarCita.ConfirmarPagoCitaServicioAsync(dto);

            // Retorna el monto final calculado (MontoTotal) con un estado 200 OK.
            return Ok(montoCalculado);
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarCita(int id, [FromBody] CitaEditarDto citaEditarDto)
        {
            citaEditarDto.CitaId = id;

            try
            {
                await _gestionarCita.EditarCitaServicioAsync(citaEditarDto);
                return Ok(new { success = true, message = "Cita editada con éxito." });
            }
            catch (ExcepcionCita ex)
            {
                if (ex.Message == ExcepcionCita.ERROR_DE_BUSQUEDA_CITA)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPatch("cambiar-estado/{citaId}/{estado}")]
        public async Task<IActionResult> CancelarCita(int citaId, EstadoCita estado)
        {
            try
            {
                var resultado = await _gestionarCita.CambiarEstadoCitaServicioAsync(citaId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new { success = resultado, message = $"Cita cambiada a {estadoTexto} con éxito." });
            }
            catch (ExcepcionCita ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("listarCitasPorEstado/{estado}")]
        public async Task<IActionResult> ListarCitasPorEstado(EstadoCita estado)
        {
            try
            {
                var citas = await _gestionarCita.ListarCitaPorEstadoServicioAsync(estado);
                return Ok(citas);
            }
            catch (ExcepcionCita ex)
            {
                return NotFound(new
                {
                    Error = ex.Message // Aquí se expone el mensaje de negocio: "No se encontro ningun cargo."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("listarCitasPorUsuario-movil/{usuarioId}")]
        public async Task<IActionResult> ListarCitasPorUsuario(int usuarioId)
        {
            try
            {
                var citas = await _gestionarCita.ListarCitasPorUsuarioAsync(usuarioId);
                return Ok(citas);
            }
            catch (ExcepcionCita ex)
            {
                return NotFound(new
                {
                    Error = ex.Message // Aquí se expone el mensaje de negocio: "No se encontro ningun cargo."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPatch("anularCita/{codigoTicket}")]
        public async Task<IActionResult> AnularCita(string codigoTicket)
        {
            try
            {
                var resultado = await _gestionarCita.AnularCitaAsync(codigoTicket);
                return Ok(new { success = resultado, message = $"Cita cancelada con éxito." });
            }
            catch (ExcepcionCita ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }
        [HttpGet("citas-usuario-responsable")]
        public async Task<IActionResult> ListarCitasUsuarioYDependientes(
            [FromQuery] int usuarioId) // En producción, esto se obtendría del token (HttpContext.User)
        {
            // Nota: Podrías usar HttpContext.User.FindFirst("UserId") para obtener el ID real.
            // Para la prueba, usamos [FromQuery] int usuarioId.

            try
            {
                if (usuarioId <= 0)
                {
                    return BadRequest(new { Error = "El ID de usuario proporcionado no es válido." });
                }

                var citas = await _gestionarCita.ListarCitasDeUsuarioYDependientesAsync(usuarioId);

                // Si el servicio devuelve una lista vacía, retornamos 200 OK con data vacía.
                return Ok(new { success = true, data = citas });
            }
            // Captura ExcepcionCita lanzada por el servicio
            catch (ExcepcionCita ex)
            {
                // ERROR_DE_VISUALIZACION_CITA se usa para errores al obtener los datos.
                return BadRequest(new { Error = ex.Message });
            }
            // Captura cualquier otro error no manejado
            catch (Exception ex)
            {
                // Detalle el error en el log del servidor
                return StatusCode(500, new { Error = "Error interno del servidor al listar citas.", Detail = ex.Message });
            }
        }
    }
}
