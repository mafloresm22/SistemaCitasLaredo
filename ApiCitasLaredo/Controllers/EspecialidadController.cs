using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;


namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EspecialidadController(GestionarEspecialidad gestionarEspecialidad) : ControllerBase
    {
        private readonly GestionarEspecialidad _gestionarEspecialidad = gestionarEspecialidad;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarEspecialidad(
            [FromQuery] int? especialidadId = null,
            [FromQuery] int? servicioId = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var especialidad = await _gestionarEspecialidad.BuscarEspecialidadAsync(especialidadId, servicioId, descripcion, estado);
                return Ok(especialidad);
            }
            catch (ExcepcionEspecialidad ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionEspecialidad.ERROR_DE_BUSQUEDA,
                    ExcepcionEspecialidad.ERROR_DE_VISUALIZACION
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
        public async Task<IActionResult> CrearEspecialidad([FromBody] EspecialidadCrearDto dtoEspecialidadCrear)
        {
            try
            {
                var id = await _gestionarEspecialidad.CrearEspecialidadServicioAsync(dtoEspecialidadCrear);
                return CreatedAtAction(
                    nameof(BuscarEspecialidad),
                    new { descripcion = dtoEspecialidadCrear.Descripcion },
                    new
                    {
                        success = true,
                        Message = "Especialidad creada con éxito.",
                        id
                    });
            }
            catch (ExcepcionEspecialidad ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception) //ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", }); //Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarEspecialidad(int id, [FromBody] EspecialidadEditarDto especialidadEditarDto)
        {
            especialidadEditarDto.EspecialidadId = id;
            try
            {
                await _gestionarEspecialidad.EditarEspecialidadServicioAsync(especialidadEditarDto);
                return Ok(new
                {
                    success = true,
                    Message = "Especialidad editada con éxito."
                });
            }
            catch (ExcepcionEspecialidad ex)
            {
                if (ex.Message == ExcepcionEspecialidad.ERROR_DE_BUSQUEDA)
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

        [HttpPatch("cambiar-estado/{especialidadId}/{estado}")]
        public async Task<IActionResult> EliminarEspecialidad(int especialidadId, EstadoGeneral estado)
        {
            try
            {
                var eliminar = await _gestionarEspecialidad.CambiarEstadoEspecialidadServicioAsync(especialidadId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new
                {
                    success = true,
                    Message = $"Especialidad cambiada a {estadoTexto} con éxito."
                });
            }
            catch (ExcepcionEspecialidad ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpGet("listarEspecialidadesPorEstado/{estado}")]
        public async Task<IActionResult> ListarEspecialidadesPorEstado(EstadoGeneral estado)
        {
            try
            {
                var especialidades = await _gestionarEspecialidad.ListarEspecialidadesPorEstadoServicioAsync(estado);
                return Ok(especialidades);
            }
            catch (ExcepcionEspecialidad ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("listarEspecialidadesPorNombre")]
        public async Task<IActionResult> ListarEspecialidadesPorNombre()
        {
            try
            {
                var especialidades = await _gestionarEspecialidad.ListarEspecialidadesPorNombreServicioAsync();
                return Ok(especialidades);
            }
            catch (ExcepcionEspecialidad ex)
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
