using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;


namespace ApiCitasLaredo.Controllers

{
    [ApiController]
    [Route("[controller]")]
    public class TipoDocumentoController(GestionarTipoDocumento gestionarTipoDocumento) : ControllerBase
    {
        private readonly GestionarTipoDocumento _gestionarTipoDocumento = gestionarTipoDocumento;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarTipoDocumentoPorDescripcion(
            [FromQuery] int? tipoDocumentoId = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var tipoDocumento = await _gestionarTipoDocumento.BuscarTipoDocumentoServicioAsync(tipoDocumentoId, descripcion, estado);
                return Ok(tipoDocumento);
            }
            catch (ExcepcionTipoDocumento ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionTipoDocumento.ERROR_DE_BUSQUEDA,
                    ExcepcionTipoDocumento.ERROR_DE_VISUALIZACION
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
        public async Task<IActionResult> CrearTipoDocumento([FromBody] TipoDocumentoCrearDto dtoTipoDocumentoCrear)
        {
            try
            {
                var id = await _gestionarTipoDocumento.CrearTipoDocumentoServicioAsync(dtoTipoDocumentoCrear);
                return CreatedAtAction(
                    nameof(BuscarTipoDocumentoPorDescripcion),
                    new { descripcion = dtoTipoDocumentoCrear.Descripcion },
                    new
                    {
                        success = true,
                        Message = "Tipo de documento creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionTipoDocumento ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }
        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarTipoDocumento(int id, [FromBody] TipoDocumentoEditarDto dtoTipoDocumentoEditar)
        {
            dtoTipoDocumentoEditar.TipoDocumentoId = id;
            try
            {
                await _gestionarTipoDocumento.EditarTipoDocumentoServicioAsync(dtoTipoDocumentoEditar);
                return Ok(new
                {
                    success = true,
                    mensaje = "Tipo de documento editado con éxito."
                });
            }
            catch (ExcepcionTipoDocumento ex)
            {
                // Si el error es de "no encontrado", devolvemos 404.
                if (ex.Message == ExcepcionTipoDocumento.ERROR_DE_BUSQUEDA)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }

                // Para errores de edición/validación (e.g., duplicidad que se maneja dentro del servicio), devolvemos 400.
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor.", ex });
            }
        }

        [HttpPatch("cambiar-estado/{tipoDocumentoId}/{estado}")]
        public async Task<IActionResult> CambiarEstadoTipoDocumento(int tipoDocumentoId, EstadoGeneral estado)
        {
            try
            {
                var resultado = await _gestionarTipoDocumento.CambiarEstadoTipoDocumentoServicioAsync(tipoDocumentoId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new { success = true, mensaje = $"Tipo de documento cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionTipoDocumento ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor.", ex });
            }
        }

        [HttpGet("listarTipoDocumentosPorEstado/{estado}")]
        public async Task<IActionResult> ListarTipoDocumentosPorEstado(EstadoGeneral estado)
        {
            try
            {
                var tiposDocumento = await _gestionarTipoDocumento.ListarTipoDocumentosPorEstadoServicioAsync(estado);
                return Ok(tiposDocumento);
            }
            catch (ExcepcionTipoDocumento ex)
            {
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
    }
}
