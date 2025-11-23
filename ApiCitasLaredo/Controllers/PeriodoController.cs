using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PeriodoController(GestionarPeriodo gestionarPeriodo) : ControllerBase
    {
        private readonly GestionarPeriodo _gestionarPeriodo = gestionarPeriodo;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarPeriodo(
            [FromQuery] int? periodoId = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var periodo = await _gestionarPeriodo.BuscarPeriodoAsync(periodoId, descripcion, estado);
                return Ok(periodo);
            }
            catch (ExcepcionPeriodo ex)
            {
                // 1. Errores de "No Encontrado" (404 Not Found)
                string[] notFoundMessages = new[]
                {
                    ExcepcionPeriodo.ERROR_DE_BUSQUEDA,
                    ExcepcionPeriodo.ERROR_DE_VISUALIZACION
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
        [HttpPost("crear/")]
        public async Task<IActionResult> CrearPeriodo([FromBody] int anio)
        {
            try
            {
                await _gestionarPeriodo.CrearPeriodoServicioAsync(anio);
                return CreatedAtAction(
                    nameof(BuscarPeriodo),
                    new { descripcion = anio.ToString() + "01" },
                    new
                    {
                        success = true,
                        Message = "Periodo creado con éxito.",
                    });
            }
            catch (ExcepcionPeriodo ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpPatch("cambiar-estado/{periodoId}/{estado}")]
        public async Task<IActionResult> EliminarPeriodo(int periodoId, EstadoGeneral estado)
        {
            try
            {
                await _gestionarPeriodo.CambiarEstadoPeriodoServicioAsync(periodoId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new { success = true, mensaje = $"Periodo cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionPeriodo ex)
            {
                return NotFound(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpGet("listarPeriodosPorEstado/{estado}")]
        public async Task<IActionResult> ListarPeriodosActivos(EstadoGeneral estado)
        {
            try
            {
                var periodos = await _gestionarPeriodo.ListarPeriodosPorEstadoServicioAsync(estado);
                return Ok(periodos);
            }
            catch (ExcepcionPeriodo ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }
    }
}
