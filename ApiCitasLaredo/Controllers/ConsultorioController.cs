using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ConsultorioController(GestionarConsultorio gestionarConsultorio) : Controller
    {
        private readonly GestionarConsultorio _gestionarConsultorio = gestionarConsultorio;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarConsultorioPorNumero(
            [FromQuery] int? consultorioId = null,
            [FromQuery] int? numero = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var consultorio = await _gestionarConsultorio.BuscarConsultorioServicioAsync(consultorioId, numero, descripcion, estado);
                return Ok(consultorio);
            }
            catch (ExcepcionConsultorio ex)
            {
                // 1. Errores de "No Encontrado" (404 Not Found)
                string[] notFoundMessages = new[]
                {
                    ExcepcionConsultorio.ERROR_DE_BUSQUEDA_CONSULTORIO,
                    ExcepcionConsultorio.ERROR_DE_VISUALIZACION_CONSULTORIO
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
        public async Task<IActionResult> CrearConsultorio([FromBody] ConsultorioCrearDto dtoConsultorioCrear)
        {
            try
            {
                var id = await _gestionarConsultorio.CrearConsultorioServicioAsync(dtoConsultorioCrear);
                return CreatedAtAction(
                    nameof(BuscarConsultorioPorNumero), //deberia quitarse por que puede haber un consultorio con el mismo numero por los turnos mañana y tarde
                    new { numero = dtoConsultorioCrear.Numero },
                    new
                    {
                        success = true,
                        Message = "Consultorio creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionConsultorio ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarConsultorio(int id, [FromBody] ConsultorioEditarDto dtoConsultorioEditar)
        {
            dtoConsultorioEditar.ConsultorioId = id;
            try
            {
                var editar = await _gestionarConsultorio.EditarConsultorioServicioAsync(dtoConsultorioEditar);
                return Ok(new { success = true, mensaje = "Consultorio editado con éxito." });
            }
            catch (ExcepcionConsultorio ex)
            {
                if (ex.Message == ExcepcionConsultorio.ERROR_DE_BUSQUEDA_CONSULTORIO)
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

        [HttpPatch("cambiar-estado/{consultorioId}/{estado}")]
        public async Task<IActionResult> EliminarConsultorio(int consultorioId, EstadoGeneral estado)
        {
            try
            {
                await _gestionarConsultorio.CambiarEstadoConsultorioServicioAsync(consultorioId, estado);
                string estadoTexto = estado.ToString();

                return Ok(new { success = true, mensaje = $"Consultorio cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionConsultorio ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpGet("listarConsultoriosPorEstado/{estado}")]
        public async Task<IActionResult> ListarConsultoriosActivos(EstadoGeneral estado)
        {
            try
            {
                var listaConsultorios = await _gestionarConsultorio.ListarConsultoriosPorEstadoServicioAsync(estado);
                return Ok(listaConsultorios);
            }
            catch (ExcepcionConsultorio ex)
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
