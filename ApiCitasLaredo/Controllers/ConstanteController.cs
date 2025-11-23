using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiCitasLaredo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConstanteController : ControllerBase
    {
        private readonly GestionarConstante _gestionarConstante;

        public ConstanteController(GestionarConstante gestionarConstante)
        {
            _gestionarConstante = gestionarConstante;
        }

        // =================================================================================
        // GET: Búsqueda
        // =================================================================================

        [HttpGet("buscar")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IEnumerable<ConstanteBuscarDto>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarConstante(
            [FromQuery] int? constanteId = null,
            [FromQuery] int? grupoId = null,
            [FromQuery] string? valor = null, // Se recibe como string en la API
            [FromQuery] string? descripcion = null)
        {
            try
            {
                // La lógica del servicio se encarga de la conversión de 'valor' (string) a INT
                var resultados = await _gestionarConstante.BuscarConstanteServicioAsync(constanteId, grupoId, valor, descripcion);
                return Ok(resultados);
            }
            catch (ExcepcionConstante ex)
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
                return StatusCode(500, new { Error = "Error interno al buscar constantes.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // POST: Creación
        // =================================================================================

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Created, Type = typeof(int))] // Retorna el ID creado
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CrearConstante([FromBody] ConstanteCrearDto dto)
        {
            try
            {
                // Validaciones básicas de modelo (ej. Valor no puede ser 0 o GrupoId no puede ser 0)
                if (dto.GrupoId <= 0 || dto.Valor <= 0 || string.IsNullOrEmpty(dto.Descripcion))
                {
                    return BadRequest(new { Error = "GrupoID, Valor y Descripción son campos obligatorios." });
                }

                int id = await _gestionarConstante.CrearConstanteServicioAsync(dto);
                return StatusCode(201, id); // 201 Created
            }
            catch (ExcepcionConstante ex)
            {
                // Errores de duplicidad, FK inválida o validación de negocio
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al crear la constante.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT: Edición
        // =================================================================================

        [HttpPut]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] // 204 No Content
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> EditarConstante([FromBody] ConstanteEditarDto dto)
        {
            try
            {
                if (dto.ConstanteId <= 0)
                {
                    return BadRequest(new { Error = "El ID de la Constante es requerido para la edición." });
                }

                // Validaciones básicas de modelo
                if (dto.GrupoId <= 0 || dto.Valor <= 0 || string.IsNullOrEmpty(dto.Descripcion))
                {
                    return BadRequest(new { Error = "GrupoID, Valor y Descripción son campos obligatorios." });
                }

                await _gestionarConstante.EditarConstanteServicioAsync(dto);
                return NoContent();
            }
            catch (ExcepcionConstante ex)
            {
                // Errores de duplicidad, validación o no encontrado
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al editar la constante.", Detalle = ex.Message });
            }
        }
    }
}