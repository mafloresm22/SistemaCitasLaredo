using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiCitasLaredo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DivisionTerritorialController : ControllerBase
    {
        private readonly GestionarDivisionTerritorial _gestionarDivisionTerritorial;

        public DivisionTerritorialController(GestionarDivisionTerritorial gestionarDivisionTerritorial)
        {
            _gestionarDivisionTerritorial = gestionarDivisionTerritorial;
        }

        // =================================================================================
        // GET: Búsqueda
        // =================================================================================

        [HttpGet("buscar")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IEnumerable<DivisionTerritorialBuscarDto>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarDivisionTerritorial(
            [FromQuery] int? divisionTerritorialId = null,
            [FromQuery] string? tipo = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var resultados = await _gestionarDivisionTerritorial.BuscarDivisionTerritorialServicioAsync(divisionTerritorialId, tipo, estado);
                return Ok(resultados);
            }
            catch (ExcepcionDivisionTerritorial ex)
            {
                if (ex.Message.Contains("ERROR_DE_BUSQUEDA"))
                {
                    // 404 Not Found si la búsqueda no devuelve resultados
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
        [ProducesResponseType((int)HttpStatusCode.Created, Type = typeof(int))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CrearDivisionTerritorial([FromBody] DivisionTerritorialCrearDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.Nombre) || string.IsNullOrEmpty(dto.Tipo) || string.IsNullOrEmpty(dto.Distrito))
                {
                    return BadRequest(new { Error = "Los campos Nombre, Tipo y Distrito son obligatorios." });
                }

                int id = await _gestionarDivisionTerritorial.CrearDivisionTerritorialServicioAsync(dto);
                return StatusCode(201, id); // 201 Created
            }
            catch (ExcepcionDivisionTerritorial ex)
            {
                // Errores de duplicidad o validación
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al crear la división territorial.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT: Edición
        // =================================================================================

        [HttpPut]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] // 204 No Content
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> EditarDivisionTerritorial([FromBody] DivisionTerritorialEditarDto dto)
        {
            try
            {
                if (dto.DivisionTerritorialId <= 0)
                {
                    return BadRequest(new { Error = "El ID de la División Territorial es requerido para la edición." });
                }
                if (string.IsNullOrEmpty(dto.Nombre) || string.IsNullOrEmpty(dto.Tipo) || string.IsNullOrEmpty(dto.Distrito))
                {
                    return BadRequest(new { Error = "Los campos Nombre, Tipo y Distrito son obligatorios." });
                }

                await _gestionarDivisionTerritorial.EditarDivisionTerritorialServicioAsync(dto);
                return NoContent();
            }
            catch (ExcepcionDivisionTerritorial ex)
            {
                // Errores de duplicidad o no encontrado
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al editar la división territorial.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT/PATCH: Cambio de Estado
        // =================================================================================

        [HttpPut("cambiar-estado/{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CambiarEstadoDivisionTerritorial(int id, [FromQuery] EstadoGeneral nuevoEstado)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { Error = "El ID de la División Territorial es inválido." });
                }

                await _gestionarDivisionTerritorial.CambiarEstadoDivisionTerritorialServicioAsync(id, nuevoEstado);
                return NoContent();
            }
            catch (ExcepcionDivisionTerritorial ex)
            {
                // Errores: ID no encontrado o validación
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al cambiar el estado de la división territorial.", Detalle = ex.Message });
            }
        }
    }
}
