using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CargoController(GestionarCargo gestionarCargo) : ControllerBase
    {
        private readonly GestionarCargo _gestionarCargo = gestionarCargo;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarCargo(
            [FromQuery] int? cargoId = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var cargo = await _gestionarCargo.BuscarCargoServicioAsync(cargoId, descripcion, estado);
                return Ok(cargo);
            }
            catch (ExcepcionCargo ex)
            {
                // 1. Errores de "No Encontrado" (404 Not Found)
                string[] notFoundMessages = new[]
                {
                    ExcepcionCargo.ERROR_DE_BUSQUEDA,
                    ExcepcionCargo.ERROR_DE_VISUALIZACION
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
        public async Task<IActionResult> CrearCargo([FromBody] CargoCrearDto cargoCrearDto)
        {
            try
            {
                var id = await _gestionarCargo.CrearCargoServicioAsync(cargoCrearDto);
                return CreatedAtAction(
                    nameof(BuscarCargo),
                    new { descripcion = cargoCrearDto.Descripcion },
                    new
                    {
                        success = true,
                        Message = "Cargo creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionCargo ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarCargo(int id, [FromBody] CargoEditarDto cargoEditarDto)
        {
            cargoEditarDto.CargoID = id;

            try
            {
                // El servicio lanza una excepción si no lo encuentra o si hay un error en la BD/negocio.
                await _gestionarCargo.EditarCargoServicioAsync(cargoEditarDto);
                return Ok(new
                {
                    success = true,
                    Message = "Cargo editado con éxito."
                });
            }
            catch (ExcepcionCargo ex)
            {
                // Si el error es de "no encontrado", devolvemos 404.
                if (ex.Message == ExcepcionCargo.ERROR_DE_BUSQUEDA)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }

                // Para errores de edición/validación (e.g., duplicidad que se maneja dentro del servicio), devolvemos 400.
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPatch("cambiar-estado/{cargoId}/{estado}")]

        public async Task<IActionResult> CambiarEstadoCargo(int cargoId, EstadoGeneral estado)
        {
            try
            {
                await _gestionarCargo.CambiarEstadoCargoServicioAsync(cargoId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new { success = true, Message = $"Cargo cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionCargo ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("listarCargosPorEstado/{estado}")]
        public async Task<IActionResult> ListarCargosPorEstado(EstadoGeneral estado)
        {
            try
            {
                var cargos = await _gestionarCargo.ListarCargoPorEstadoServicioAsync(estado);
                return Ok(cargos);
            }
            // 3. Manejo de Excepciones de Negocio (Capa 2)
            catch (ExcepcionCargo ex)
            {
                // Cuando no se encuentra el recurso, 404 es ideal.
                // Si el mensaje es "No se encontro ningun cargo", devolvemos NotFound.
                // Para otros errores de negocio (duplicidad, etc.), se usaría BadRequest (400).
                return NotFound(new
                {
                    Error = ex.Message // Aquí se expone el mensaje de negocio: "No se encontro ningun cargo."
                });
            }
            // 4. Manejo de Errores Desconocidos (Catch-all)
            catch (Exception)
            {
                // Errores de la base de datos, NullReferenceException, etc.
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }
    }
}
