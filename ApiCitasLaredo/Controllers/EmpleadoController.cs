using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmpleadoController(GestionarEmpleado gestionarEmpleado) : ControllerBase
    {
        private readonly GestionarEmpleado _gestionarEmpleado = gestionarEmpleado;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarEmpleado(
            [FromQuery] int? empleadoId = null,
            [FromQuery] string? numeroDocumento = null,
            [FromQuery] int? empleadoCargo = null,
            [FromQuery] EstadoEmpleado? estado = null)
        {
            try
            {
                var empleado = await _gestionarEmpleado.BuscarEmpleadoServicioAsync(empleadoId, numeroDocumento, empleadoCargo, estado);
                return Ok(empleado);
            }
            catch (ExcepcionEmpleado ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionEmpleado.ERROR_DE_BUSQUEDA_EMPLEADO,
                    ExcepcionEmpleado.ERROR_DE_VISUALIZACION_EMPLEADO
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
        public async Task<IActionResult> CrearEmpleado([FromBody] EmpleadoCrearDto dtoEmpleadoCrear)
        {
            try
            {
                var id = await _gestionarEmpleado.CrearEmpleadoServicioAsync(dtoEmpleadoCrear);

                return CreatedAtAction(
                    nameof(BuscarEmpleado),
                    new { numeroDocumento = dtoEmpleadoCrear.NumeroDocumento },
                    new
                    {
                        success = true,
                        Message = "Empleado creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionEmpleado ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }


        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarEmpleado(int id, [FromBody] EmpleadoEditarDto dtoEmpleadoEditar)
        {
            dtoEmpleadoEditar.EmpleadoID = id;

            try
            {
                await _gestionarEmpleado.EditarEmpleadoServicioAsync(dtoEmpleadoEditar);
                return Ok(new { success = true, mensaje = "Empleado editado con éxito." });
            }
            catch (ExcepcionEmpleado ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("cambiar-estado/{empleadoId}/{estado}")]
        public async Task<IActionResult> EliminarEmpleado(int empleadoId, EstadoEmpleado estado)
        {
            try
            {
                await _gestionarEmpleado.CambiarEstadoEmpleadoServicioAsync(empleadoId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new { success = true, mensaje = $"Empleado cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionEmpleado ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor.", ex });
            }
        }

        [HttpGet("listarEmpleadosPorEstado/{estado}")]
        public async Task<IActionResult> ListarEmpleadosPorEstado(EstadoEmpleado estado)
        {
            try
            {
                var empleados = await _gestionarEmpleado.ListarEmpleadosPorEstadoServicioAsync(estado);
                return Ok(empleados);
            }
            catch (ExcepcionEmpleado ex)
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
