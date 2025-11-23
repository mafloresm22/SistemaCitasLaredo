using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiCitasLaredo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GrupoController(GestionarGrupo gestionarGrupo) : ControllerBase
    {
        private readonly GestionarGrupo _gestionarGrupo = gestionarGrupo;

        // =================================================================================
        // GET: Búsqueda
        // =================================================================================

        [HttpGet("buscar")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IEnumerable<GrupoBuscarDto>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarGrupo(
            [FromQuery] int? grupoId = null,
            [FromQuery] string? descripcion = null)
        {
            try
            {
                var resultados = await _gestionarGrupo.BuscarGrupoServicioAsync(grupoId, descripcion);
                return Ok(resultados);
            }
            catch (ExcepcionGrupo ex)
            {
                // Manejo de error de búsqueda (404 Not Found)
                if (ex.Message.Contains("ERROR_DE_BUSQUEDA"))
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno al buscar grupos.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // POST: Creación
        // =================================================================================

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Created, Type = typeof(int))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CrearGrupo([FromBody] GrupoCrearDto dto)
        {
            try
            {
                int id = await _gestionarGrupo.CrearGrupoServicioAsync(dto);
                return StatusCode(201, id); // 201 Created
            }
            catch (ExcepcionGrupo ex)
            {
                // Errores de duplicidad o validación
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al crear el grupo.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT: Edición
        // =================================================================================

        [HttpPut]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] // 204 No Content
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> EditarGrupo([FromBody] GrupoEditarDto dto)
        {
            try
            {
                if (dto.GrupoId <= 0)
                {
                    return BadRequest(new { Error = "El ID del Grupo es requerido para la edición." });
                }

                await _gestionarGrupo.EditarGrupoServicioAsync(dto);
                return NoContent();
            }
            catch (ExcepcionGrupo ex)
            {
                // Errores de duplicidad, validación o no encontrado
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al editar el grupo.", Detalle = ex.Message });
            }
        }
    }
}