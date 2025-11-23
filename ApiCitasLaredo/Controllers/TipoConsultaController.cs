using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TipoConsultaController(GestionarTipoConsulta gestionarTipoConsulta) : ControllerBase
    {
        private readonly GestionarTipoConsulta _gestionarTipoConsulta = gestionarTipoConsulta;
        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarTipoConsulta(
            [FromQuery] int? tipoDocumentoId = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var tipoConsulta = await _gestionarTipoConsulta.BuscarTipoConsultaServicioAsync(tipoDocumentoId, descripcion, estado);
                return Ok(tipoConsulta);
            }
            catch (ExcepcionTipoConsulta ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionTipoConsulta.ERROR_DE_BUSQUEDA_TIPO_CONSULTA,
                    ExcepcionTipoConsulta.ERROR_DE_VISUALIZACION_TIPO_CONSULTA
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
        public async Task<IActionResult> CrearTipoConsulta([FromBody] TipoConsultaCrearDto dtoTipoConsultaCrear)
        {
            try
            {
                var id = await _gestionarTipoConsulta.CrearTipoConsultaServicioAsync(dtoTipoConsultaCrear);
                return CreatedAtAction(
                    nameof(BuscarTipoConsulta),
                    new { descripcion = dtoTipoConsultaCrear.Descripcion },
                    new
                    {
                        success = true,
                        Message = "Tipo de consulta creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionTipoConsulta ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarTipoConsulta(int id, [FromBody] TipoConsultaEditarDto tipoConsultaEditarDto)
        {
            tipoConsultaEditarDto.TipoConsultaId = id;
            try
            {
                await _gestionarTipoConsulta.EditarTipoConsultaServicioAsync(tipoConsultaEditarDto);
                return Ok(new
                {
                    success = true,
                    Message = "Tipo de consulta editado con éxito."
                });
            }
            catch (ExcepcionTipoConsulta ex)
            {
                if (ex.Message == ExcepcionTipoConsulta.ERROR_DE_BUSQUEDA_TIPO_CONSULTA)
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

        [HttpPatch("cambiar-estado/{tipoConsultaId}/{estado}")]
        public async Task<IActionResult> CambiarEstadoTipoConsulta(int tipoConsultaId, EstadoGeneral estado)
        {
            try
            {
                await _gestionarTipoConsulta.CambiarEstadoTipoConsultaServicioAsync(tipoConsultaId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new
                {
                    success = true,
                    Message = $"Tipo de consulta cambiado a {estadoTexto} con éxito."
                });
            }
            catch (ExcepcionTipoConsulta ex)
            {
                return NotFound(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpGet("listarTipoConsultasPorEstado/{estado}")]
        public async Task<IActionResult> ListarTipoConsultas(EstadoGeneral estado)
        {
            try
            {
                var lista = await _gestionarTipoConsulta.ListarTipoConsultasPorEstadoServicioAsync(estado);
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }
    }
}
