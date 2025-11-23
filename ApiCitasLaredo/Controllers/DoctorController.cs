using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DoctorController(GestionarDoctor gestionarDoctor) : ControllerBase
    {
        private readonly GestionarDoctor _gestionarDoctor = gestionarDoctor;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarDoctor(
            [FromQuery] int? doctorId = null,
            [FromQuery] int? doctorEspecialidadId = null,
            [FromQuery] int? doctorTipoContratoId = null,
            [FromQuery] string? numeroDocumento = null,
            [FromQuery] EstadoDoctor? estado = null)
        {
            try
            {
                var doctor = await _gestionarDoctor.BuscarDoctorServicioAsync(doctorId, doctorEspecialidadId, doctorTipoContratoId, numeroDocumento, estado);
                return Ok(doctor);
            }
            catch (ExcepcionDoctor ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionDoctor.ERROR_DE_BUSQUEDA,
                    ExcepcionDoctor.ERROR_DE_VISUALIZACION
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
        public async Task<IActionResult> CrearDoctor([FromBody] DoctorCrearDto dtoDoctorCrear)
        {
            try
            {
                var id = await _gestionarDoctor.CrearDoctorServicioAsync(dtoDoctorCrear);
                return CreatedAtAction(nameof(BuscarDoctor),//nose si este bien ;/,
                    new
                    {
                        success = true,
                        Message = "Doctor creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionDoctor ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarDoctor(int id, [FromBody] DoctorEditarDto dtoDoctorEditar)
        {
            dtoDoctorEditar.DoctorId = id;
            try
            {
                await _gestionarDoctor.EditarDoctorServicioAsync(dtoDoctorEditar);
                return Ok(new
                {
                    success = true,
                    Message = "Doctor editado con éxito."
                });
            }
            catch (ExcepcionDoctor ex)
            {
                if (ex.Message == ExcepcionDoctor.ERROR_DE_BUSQUEDA)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });

                }
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }

        [HttpPatch("cambiar-estado/{doctorId}/{estado}")]
        public async Task<IActionResult> CambiarEstadoDoctor(int doctorId, EstadoDoctor estado)
        {
            try
            {
                var eliminar = await _gestionarDoctor.CambiarEstadoDoctorServicioAsync(doctorId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new
                {
                    success = true,
                    Message = $"Doctor cambiado a {estadoTexto} con éxito."
                });
            }
            catch (ExcepcionDoctor ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("listarDoctoresPorEstado/{estado}")]
        public async Task<IActionResult> ListarDoctoresPorEstado(EstadoDoctor estado)
        {
            try
            {
                var doctores = await _gestionarDoctor.ListarDoctoresPorEstadoServicioAsync(estado);
                return Ok(doctores);
            }
            catch (ExcepcionDoctor ex)
            {
                // Para otros errores de negocio (duplicidad, etc.), se usaría BadRequest (400).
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

        [HttpGet("listarDoctoresPorEspecialidad/{especialidadId}")]
        public async Task<IActionResult> ListarDoctoresPorEspecialidad(int especialidadId)
        {
            try
            {
                var doctores = await _gestionarDoctor.ListarDoctoresPorEstadoServicioAsync(especialidadId);
                return Ok(doctores);
            }
            catch (ExcepcionDoctor ex)
            {
                // Para otros errores de negocio (duplicidad, etc.), se usaría BadRequest (400).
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

        [HttpGet("buscarPorNombre")]
        public async Task<IActionResult> BuscarDoctorPorNombre(
            [FromQuery] string doctorNombre)
        {
            try
            {
                var doctor = await _gestionarDoctor.BuscarDoctorPorNombreServicioAsync(doctorNombre);
                return Ok(doctor);
            }
            catch (ExcepcionDoctor ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionDoctor.ERROR_DE_BUSQUEDA,
                    ExcepcionDoctor.ERROR_DE_VISUALIZACION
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
    }
}
