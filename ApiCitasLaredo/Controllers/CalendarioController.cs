using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CalendarioController (GestionarCalendario gestionarCalendario) : ControllerBase
    {
        private readonly GestionarCalendario _gestionarCalendario = gestionarCalendario;

        [HttpGet("listarCalendario-anio-mes/{anio}")]
        public async Task<IActionResult> ListarMesesPorAnio(int anio, [FromQuery] int mes)
        {
            try
            {
                var calendario = await _gestionarCalendario.ListarMesesPorAnioServicioAsync(anio, mes);
                return Ok(calendario);
            }
            catch (ExcepcionCalendario ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("listarCalendario-periodo/{periodoId}")]
        public async Task<IActionResult> ListarCalendarioPorPeriodo(int periodoId)
        {
            try
            {
                var calendario = await _gestionarCalendario.ListarCalendarioPorPeriodoAsync(periodoId);
                return Ok(calendario);
            }
            catch (ExcepcionCalendario ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }
    }
}
