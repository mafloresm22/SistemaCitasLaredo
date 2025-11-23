using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TipoContratoController(GestionarTipoContrato gestionarTipoContrato) : ControllerBase
    {
        private readonly GestionarTipoContrato _gestionarTipoContrato = gestionarTipoContrato;
        [HttpGet("buscar")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IEnumerable<TipoContratoBuscarDto>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> BuscarTipoContrato(
             [FromQuery] int? tipoContratoId = null,
             [FromQuery] string? descripcion = null,
             [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var resultados = await _gestionarTipoContrato.BuscarTipoContratoServicioAsync(tipoContratoId, descripcion, estado);
                return Ok(resultados);
            }
            catch (ExcepcionTipoContrato ex)
            {
                // Manejo de errores de negocio: 404 si no encuentra, 400 para otros errores (ej. validaciones)
                if (ex.Message.Contains("No se encontró") || ex.Message.Contains("ERROR_DE_BUSQUEDA"))
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message });
            }
        }

        [HttpGet("listar-por-estado")]
        public async Task<IActionResult> ListarTipoContratoPorEstado([FromQuery] EstadoGeneral estado)
        {
            try
            {
                var resultados = await _gestionarTipoContrato.ListarTipoContratoPorEstadoServicioAsync(estado);
                return Ok(resultados);
            }
            catch (ExcepcionTipoContrato ex)
            {
                if (ex.Message.Contains("No se encontró") || ex.Message.Contains("ERROR_DE_BUSQUEDA"))
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // POST: Creación
        // =================================================================================

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Created, Type = typeof(int))] // Retorna el ID creado
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CrearTipoContrato([FromBody] TipoContratoCrearDto dto)
        {
            try
            {
                int id = await _gestionarTipoContrato.CrearTipoContratoServicioAsync(dto);
                // Retorna 201 Created junto con el ID del recurso
                return StatusCode(201, id);
            }
            catch (ExcepcionTipoContrato ex)
            {
                // Errores de duplicidad o validación
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al crear el tipo de contrato.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT: Edición
        // =================================================================================

        [HttpPut]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] // 204 No Content indica éxito sin cuerpo de respuesta
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> EditarTipoContrato([FromBody] TipoContratoEditarDto dto)
        {
            try
            {
                // Asegurar que el ID del DTO sea válido para la edición
                if (dto.TipoContratoId <= 0)
                {
                    return BadRequest(new { Error = "El ID del Tipo de Contrato es requerido para la edición." });
                }

                await _gestionarTipoContrato.EditarTipoContratoServicioAsync(dto);
                return NoContent();
            }
            catch (ExcepcionTipoContrato ex)
            {
                // Errores de duplicidad, validación o no encontrado
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al editar el tipo de contrato.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT/PATCH: Cambio de Estado
        // =================================================================================

        [HttpPut("cambiar-estado/{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CambiarEstadoTipoContrato(int id, [FromQuery] EstadoGeneral nuevoEstado)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { Error = "El ID del Tipo de Contrato es inválido." });
                }

                await _gestionarTipoContrato.CambiarEstadoTipoContratoServicioAsync(id, nuevoEstado);
                return NoContent();
            }
            catch (ExcepcionTipoContrato ex)
            {
                // Errores: ID no encontrado o estado inválido
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al cambiar el estado del tipo de contrato.", Detalle = ex.Message });
            }
        }
    }
}
