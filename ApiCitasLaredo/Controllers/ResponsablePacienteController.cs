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
    public class ResponsablePacienteController : ControllerBase
    {
        private readonly GestionarResponsablePaciente _gestionarResponsablePaciente;

        public ResponsablePacienteController(GestionarResponsablePaciente gestionarResponsablePaciente)
        {
            _gestionarResponsablePaciente = gestionarResponsablePaciente;
        }

        // =================================================================================
        // GET: Búsqueda (Usa claves compuestas como Query Parameters)
        // =================================================================================

        [HttpGet("buscar")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IEnumerable<ResponsablePacienteBuscarDto>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> BuscarResponsablePaciente(
            [FromQuery] int? responsableId = null,
            [FromQuery] int? pacienteId = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var resultados = await _gestionarResponsablePaciente.BuscarResponsablePacienteServicioAsync(responsableId, pacienteId, estado);
                return Ok(resultados);
            }
            catch (ExcepcionResponsablePaciente ex)
            {
                if (ex.Message.Contains(ExcepcionResponsablePaciente.ERROR_DE_BUSQUEDA))
                {
                    // 404 Not Found si la búsqueda no devuelve resultados
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno al buscar relaciones de responsabilidad.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // POST: Creación
        // =================================================================================

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CrearResponsablePaciente([FromBody] ResponsablePacienteCrearEditarDto dto)
        {
            try
            {
                // Validación básica de IDs requeridos para la clave compuesta
                if (dto.ResponsableUsuarioId <= 0 || dto.PacienteACargoId <= 0)
                {
                    return BadRequest(new { Error = "Los IDs de Responsable y Paciente son obligatorios." });
                }

                await _gestionarResponsablePaciente.CrearResponsablePacienteServicioAsync(dto);
                return StatusCode(201, new { Message = "Relación de responsabilidad registrada exitosamente." }); // 201 Created
            }
            catch (ExcepcionResponsablePaciente ex)
            {
                // Errores de duplicidad, FK inválida o validación
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al crear la relación.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT: Edición
        // =================================================================================

        [HttpPut]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] // 204 No Content
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> EditarResponsablePaciente([FromBody] ResponsablePacienteCrearEditarDto dto)
        {
            try
            {
                // Validación de IDs clave
                if (dto.ResponsableUsuarioId <= 0 || dto.PacienteACargoId <= 0)
                {
                    return BadRequest(new { Error = "Los IDs de Responsable y Paciente son requeridos para la edición." });
                }

                await _gestionarResponsablePaciente.EditarResponsablePacienteServicioAsync(dto);
                return NoContent();
            }
            catch (ExcepcionResponsablePaciente ex)
            {
                // Errores de duplicidad o no encontrado
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al editar la relación.", Detalle = ex.Message });
            }
        }

        // =================================================================================
        // PUT/PATCH: Cambio de Estado (Usa claves compuestas en la ruta)
        // =================================================================================

        [HttpPut("cambiar-estado/{responsableId}/{pacienteId}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CambiarEstadoResponsablePaciente(int responsableId, int pacienteId, [FromQuery] EstadoGeneral nuevoEstado)
        {
            try
            {
                if (responsableId <= 0 || pacienteId <= 0)
                {
                    return BadRequest(new { Error = "Los IDs de Responsable y Paciente son inválidos." });
                }

                await _gestionarResponsablePaciente.CambiarEstadoResponsablePacienteServicioAsync(responsableId, pacienteId, nuevoEstado);
                return NoContent();
            }
            catch (ExcepcionResponsablePaciente ex)
            {
                // Errores: Relación no encontrada o validación
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al cambiar el estado de la relación.", Detalle = ex.Message });
            }
        }

        [HttpGet("listarPacientesACargoPorUsuario/{usuarioId}")]
        public async Task<IActionResult> ListarUsuariosActivos(int usuarioId)
        {
            try
            {
                var pacientes = await _gestionarResponsablePaciente.ListarPacientesACargoServicio(usuarioId);
                return Ok(pacientes);
            }
            catch (ExcepcionResponsablePaciente ex)
            {
                return NotFound(new
                {
                    Error = ex.Message // Aquí se expone el mensaje de negocio: "No se encontro ningun cargo."
                });
            }
            catch (Exception)
            {
                // CORRECCIÓN 6: Se corrige el mensaje de error interno.
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }
    }
}
