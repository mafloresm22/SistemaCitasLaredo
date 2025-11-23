using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MotivoConsultaController(GestionarMotivoConsulta gestionarMotivoConsulta) : ControllerBase
    {
        private readonly GestionarMotivoConsulta _gestionarMotivoConsulta = gestionarMotivoConsulta;
        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarMotivoConsultaPorDescripcion(
            [FromQuery] int? motivoConsultaId = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var motivoConsulta = await _gestionarMotivoConsulta.BuscarMotivoConsultaServicioAsync(motivoConsultaId, descripcion, estado);
                return Ok(motivoConsulta);
            }
            catch (ExcepcionMotivoConsulta ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionMotivoConsulta.ERROR_DE_BUSQUEDA_MOTIVO_CONSULTA,
                    ExcepcionMotivoConsulta.ERROR_DE_VISUALIZACION_MOTIVO_CONSULTA
                };

                if (notFoundMessages.Contains(ex.Message))
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message }); // 400 Bad Request
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }
        [HttpPost("crear")]
        public async Task<IActionResult> CrearMotivoConsulta([FromBody] MotivoConsultaCrearDto dtoMotivoConsultaCrear)
        {
            try
            {
                var id = await _gestionarMotivoConsulta.CrearMotivoConsultaServicioAsync(dtoMotivoConsultaCrear);
                return CreatedAtAction(
                    nameof(BuscarMotivoConsultaPorDescripcion),
                    new { descripcion = dtoMotivoConsultaCrear.Descripcion },
                    new
                    {
                        success = true,
                        Message = "Motivo de consulta creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionMotivoConsulta ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarMotivoConsulta(int id, [FromBody] MotivoConsultaEditarDto dtoMotivoConsultaEditar)
        {
            dtoMotivoConsultaEditar.MotivoConsultaId = id;
            try
            {
                var editar = await _gestionarMotivoConsulta.EditarMotivoConsultaServicioAsync(dtoMotivoConsultaEditar);
                return Ok(new { success = true, mensaje = "Motivo de consulta editado con éxito." });
            }
            catch (ExcepcionMotivoConsulta ex)
            {
                if (ex.Message == ExcepcionCargo.ERROR_DE_BUSQUEDA)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpPatch("cambiar-estado/{motivoConsultaId}/{estado}")]
        public async Task<IActionResult> EliminarMotivoConsulta(int motivoConsultaId, EstadoGeneral estado)
        {
            try
            {
                await _gestionarMotivoConsulta.CambiarMotivoConsultaPorEstadoServicioAsync(motivoConsultaId, estado);
                string estadoTexto = estado.ToString();

                return Ok(new { success = true, mensaje = $"Motivo de consulta cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionMotivoConsulta ex)
            {
                return NotFound(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpGet("listarMotivosConsultaPorEstado/{estado}")]
        public async Task<IActionResult> ListarMotivosConsultaActivos(EstadoGeneral estado)
        {
            try
            {
                var lista = await _gestionarMotivoConsulta.ListarMotivoConsultasPorEstadoServicioAsync(estado);
                return Ok(lista);
            }
            catch (ExcepcionMotivoConsulta ex)
            {
                return NotFound(new
                {
                    Error = ex.Message // Aquí se expone el mensaje de negocio: "No se encontro ningun cargo."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }
    }
}
