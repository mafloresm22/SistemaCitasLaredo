using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiCitasLaredo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurnoConstanteController(GestionarTurnoConstante gestionarTurnoConstante) : ControllerBase
    {
        private readonly GestionarTurnoConstante _gestionarTurnoConstante = gestionarTurnoConstante;

        // =================================================================================
        // GET: Búsqueda y Listado
        // =================================================================================

        [HttpGet("buscar")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IEnumerable<TurnoConstanteBuscarDto>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarTurnoConstante(
            [FromQuery] int? turnoConstanteId = null,
            [FromQuery] int? grupoId = null,
            [FromQuery] string? valor = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] string? turno = null)
        {
            try
            {
                var resultados = await _gestionarTurnoConstante.BuscarTurnoConstanteServicioAsync(turnoConstanteId, grupoId, valor, descripcion, turno);
                return Ok(resultados);
            }
            catch (ExcepcionTurnoConstante ex)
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
                return StatusCode(500, new { Error = "Error interno al buscar turnos constantes.", Detalle = ex.Message });
            }
        }

        [HttpGet("listar")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IEnumerable<TurnoConstanteBuscarDto>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> ListarTurnoConstante()
        {
            try
            {
                var resultados = await _gestionarTurnoConstante.ListarTurnoConstanteServicioAsync();
                return Ok(resultados);
            }
            catch (ExcepcionTurnoConstante ex)
            {
                if (ex.Message.Contains("ERROR_DE_BUSQUEDA"))
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno al listar turnos constantes.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // POST: Creación
        // =================================================================================

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Created, Type = typeof(int))] // Retorna el ID creado
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CrearTurnoConstante([FromBody] TurnoConstanteCrearDto dto)
        {
            try
            {
                int id = await _gestionarTurnoConstante.CrearTurnoConstanteServicioAsync(dto);
                // 201 Created
                return StatusCode(201, id);
            }
            catch (ExcepcionTurnoConstante ex)
            {
                // Errores de duplicidad, FK inválida o validación
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al crear el turno constante.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT: Edición
        // =================================================================================

        [HttpPut]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] // 204 No Content
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> EditarTurnoConstante([FromBody] TurnoConstanteEditarDto dto)
        {
            try
            {
                if (dto.TurnoConstanteId <= 0)
                {
                    return BadRequest(new { Error = "El ID del Turno Constante es requerido para la edición." });
                }

                await _gestionarTurnoConstante.EditarTurnoConstanteServicioAsync(dto);
                return NoContent();
            }
            catch (ExcepcionTurnoConstante ex)
            {
                // Errores de duplicidad, validación o no encontrado
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al editar el turno constante.", Detalle = ex.Message });
            }
        }
    }
}