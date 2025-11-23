using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DiagnosticoController(GestionarDiagnostico gestionarDiagnostico) : ControllerBase
    {
        private readonly GestionarDiagnostico _gestionarDiagnostico = gestionarDiagnostico;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarDiagnosticoPorCita(
            [FromQuery] int? diagnosticoId = null,
            [FromQuery] int? citaId = null,
            [FromQuery] int? pacienteId = null,
            [FromQuery] DateTime? fechaRegistro = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var diagnostico = await _gestionarDiagnostico.BuscarDiagnosticoServicioAsync(diagnosticoId, citaId, pacienteId, fechaRegistro, estado);
                return Ok(diagnostico);
            }
            catch (ExcepcionDiagnostico ex)
            {
                string[] notFoundMessages = new[]
                                {
                    ExcepcionDiagnostico.ERROR_DE_BUSQUEDA_DIAGNOSTICO,
                    ExcepcionDiagnostico.ERROR_DE_VISUALIZACION_DIAGNOSTICO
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

        [HttpPost("crear")]
        public async Task<IActionResult> CrearDiagnostico([FromBody] DiagnosticoCrearDto dtoDiagnosticoCrear)
        {
            try
            {
                var id = await _gestionarDiagnostico.CrearDiagnosticoServicioAsync(dtoDiagnosticoCrear);
                return CreatedAtAction(
                    nameof(BuscarDiagnosticoPorCita),
                    new { cita = dtoDiagnosticoCrear.CitaId },
                    new
                    {
                        success = true,
                        Message = "Diagnostico creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionDiagnostico ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarDiagnostico(int id, [FromBody] DiagnosticoEditarDto dtoDiagnosticoEditar)
        {
            dtoDiagnosticoEditar.DiagnosticoId = id;
            try
            {
                await _gestionarDiagnostico.EditarDiagnosticoServicioAsync(dtoDiagnosticoEditar);
                return Ok(new { success = true, mensaje = "Diagnostico editado con éxito." });
            }
            catch (ExcepcionDiagnostico ex)
            {
                if (ex.Message == ExcepcionDiagnostico.ERROR_DE_BUSQUEDA_DIAGNOSTICO)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }

                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("cambiar-estado/{diagnosticoId}/{estado}")]
        public async Task<IActionResult> CambiarEstadoDiagnostico(int diagnosticoId, EstadoGeneral estado)
        {
            try
            {
                await _gestionarDiagnostico.CambiarDiagnosticoPorEstadoServicioAsync(diagnosticoId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new { success = true, mensaje = $"Diagnostico cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionDiagnostico ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpGet("listarDiagnosticosPorEstado/{estado}")]
        public async Task<IActionResult> ListarDiagnosticosActivos(EstadoGeneral estado)
        {
            try
            {
                var diagnosticos = await _gestionarDiagnostico.ListarDiagnosticosPorEstadoServicioAsync(estado);
                return Ok(diagnosticos);
            }
            catch (ExcepcionDiagnostico ex)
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
