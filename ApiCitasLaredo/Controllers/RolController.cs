using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums; // Nota: Esta dependencia sigue siendo necesaria para el CASTEOS
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RolController(GestionarRol gestionarRol) : ControllerBase
    {
        private readonly GestionarRol _gestionarRol = gestionarRol;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarRol(
            [FromQuery] int? rolId = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var rol = await _gestionarRol.BuscarRolAsync(rolId, descripcion, estado);
                return Ok(rol);
            }
            catch (ExcepcionRol ex)
            {
                // 1. Errores de "No Encontrado" (404 Not Found)
                string[] notFoundMessages = new[]
                {
                    ExcepcionRol.ERROR_DE_BUSQUEDA,
                    ExcepcionRol.ERROR_DE_VISUALIZACION
                };

                if (notFoundMessages.Contains(ex.Message))
                {
                    return NotFound(new { Error = ex.Message });
                }

                // 2. Errores de Diagnóstico/Conflicto/Duplicación (400 Bad Request)
                // Esto incluye los nuevos errores detallados de conflicto de parámetros.
                return BadRequest(new { Error = ex.Message }); // 400 Bad Request
            }
            // CAPA 1: Manejo de errores internos desconocidos
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPost("crear")]
        public async Task<IActionResult> CrearRol([FromBody] RolCrearDto dtoRolCrear)
        {
            try
            {
                var id = await _gestionarRol.CrearRolServicioAsync(dtoRolCrear);

                return CreatedAtAction(
                    nameof(BuscarRol),
                    new { descripcion = dtoRolCrear.Descripcion },
                    new
                    {
                        success = true,
                        Message = "Rol creado con éxito.",
                        id
                    });
            }
            catch (ArgumentException ex)
            {
                // Esto captura la excepción lanzada por ValidadorPropiedad.TextoNoVacio
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (ExcepcionRol ex)
            {
                if (ex.Message.StartsWith(ExcepcionRol.ERROR_DE_DUPLICACION_DE_ROL)) // Usando tu constante previa
                {
                    return Conflict(new { success = false, mensaje = ex.Message }); // 409
                }

                return BadRequest(new { success = false, mensaje = ex.Message }); // 400
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarRol(int id, [FromBody] RolEditarDto rolEditarDto)
        {
            rolEditarDto.RolId = id;

            try
            {
                await _gestionarRol.EditarRolServicioAsync(rolEditarDto); // Lanza ExcepcionRol si falla

                return Ok(new
                {
                    success = true,
                    Message = "Rol editado con éxito."
                });
            }
            catch (ArgumentException ex)
            {
                // Esto captura la excepción lanzada por ValidadorPropiedad.TextoNoVacio
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (ExcepcionRol ex)
            {
                // 1. Error de No Encontrado (404)
                if (ex.Message == ExcepcionRol.ERROR_DE_BUSQUEDA)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }

                // 2. Otros errores de edición/validación (400 Bad Request)
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                //al pasar a producción eliminar: Detalle = ex.Message, Pila = ex.StackTrace.
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("cambiar-estado/{rolId}/{estado}")]
        public async Task<IActionResult> CambiarEstadoRol(int rolId, EstadoGeneral estado) // Usa el Enum de DTO
        {
            try
            {
                await _gestionarRol.CambiarEstadoRolServicioAsync(rolId, estado);

                string estadoTexto = estado.ToString();

                return Ok(new { success = true, Message = $"Rol cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionRol ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                // Se eliminó la exposición de la excepción genérica
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("listarRolesPorEstado/{estado}")]
        public async Task<IActionResult> ListarRolesPorEstado(EstadoGeneral estado)
        {
            try
            {
                var roles = await _gestionarRol.ListarRolesPorEstadoServicioAsync(estado);

                return Ok(roles);
            }
            catch (ExcepcionRol ex)
            {
                // Si el mensaje es "No se encontro ningun rol.", devolvemos 404.
                if (ex.Message == ExcepcionRol.ERROR_DE_VISUALIZACION)
                {
                    return NotFound(new { Error = ex.Message });
                }

                // Otros errores de negocio (400)
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }
    }
}