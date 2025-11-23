using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TipoFamiliarController(GestionarTipoFamiliar gestionarTipoFamiliar) : ControllerBase
    {
        private readonly GestionarTipoFamiliar _gestionarTipoFamiliar = gestionarTipoFamiliar;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarTipoFamiliar(
            [FromQuery] int? tipoFamiliarId = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var resultados = await _gestionarTipoFamiliar.BuscarTipoFamiliarServicioAsync(tipoFamiliarId, descripcion, estado);
                return Ok(resultados);
            }
            catch (ExcepcionTipoFamiliar ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionTipoFamiliar.ERROR_DE_BUSQUEDA,
                    ExcepcionTipoFamiliar.ERROR_DE_VISUALIZACION
                };

                if (notFoundMessages.Contains(ex.Message))
                    return NotFound(new { Error = ex.Message });

                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPost("crear")]
        public async Task<IActionResult> CrearTipoFamiliar([FromBody] TipoFamiliarCrearDto dto)
        {
            try
            {
                var id = await _gestionarTipoFamiliar.CrearTipoFamiliarServicioAsync(dto);
                return CreatedAtAction(
                    nameof(BuscarTipoFamiliar),
                    new { descripcion = dto.Descripcion },
                    new { success = true, Message = "Tipo familiar creado con éxito.", id }
                );
            }
            catch (ExcepcionTipoFamiliar ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarTipoFamiliar(int id, [FromBody] TipoFamiliarEditarDto dto)
        {
            dto.TipoFamiliarID = id;

            try
            {
                await _gestionarTipoFamiliar.EditarTipoFamiliarServicioAsync(dto);
                return Ok(new { success = true, Message = "Tipo familiar editado con éxito." });
            }
            catch (ExcepcionTipoFamiliar ex)
            {
                if (ex.Message == ExcepcionTipoFamiliar.ERROR_DE_BUSQUEDA)
                    return NotFound(new { success = false, mensaje = ex.Message });

                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPatch("cambiar-estado/{tipoFamiliarId}/{estado}")]
        public async Task<IActionResult> CambiarEstadoTipoFamiliar(int tipoFamiliarId, EstadoGeneral estado)
        {
            try
            {
                await _gestionarTipoFamiliar.CambiarEstadoTipoFamiliarServicioAsync(tipoFamiliarId, estado);
                return Ok(new { success = true, Message = $"Tipo familiar cambiado a {estado} con éxito." });
            }
            catch (ExcepcionTipoFamiliar ex)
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
