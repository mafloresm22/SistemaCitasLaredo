using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ServicioController (GestionarServicio gestionarServicio) : Controller
    {
        private readonly GestionarServicio _gestionarServicio = gestionarServicio;

        // ----------------------- 1. CREAR SERVICIO (POST /Servicio/crear) -----------------------

        [HttpPost("crear")]
        public async Task<IActionResult> CrearServicio([FromBody] ServicioCrearDto dtoCrear)
        {
            try
            {
                var id = await _gestionarServicio.CrearServicioServicioAsync(dtoCrear);

                return CreatedAtAction(
                    nameof(BuscarServicio),
                    new { servicioID = id, descripcion = dtoCrear.Descripcion },
                    new
                    {
                        success = true,
                        message = "Servicio creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionServicio ex)
            {
                // 1. Error de Duplicidad (409 Conflict)
                if (ex.Message.StartsWith(ExcepcionServicio.ERROR_DESCRIPCION_DUPLICADA))
                {
                    return Conflict(new { success = false, message = ex.Message });
                }

                // 2. Otros errores de negocio (400 Bad Request)
                return BadRequest(new { success = false, message = ex.Message });
            }
            // Captura de errores críticos (500 Internal Server Error)
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error interno al crear el servicio.", detail = ex.Message });
            }
        }

        // ----------------------- 2. BUSCAR SERVICIO (GET /Servicio/buscar) -----------------------

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarServicio(
            [FromQuery] int? servicioID,
            [FromQuery] string? descripcion,
            [FromQuery] int? estado,
            [FromQuery] int? grupoID)
        {
            try
            {
                var servicioFiltro = new Servicio
                {
                    ServicioID = servicioID,
                    Descripcion = descripcion,
                    Estado = estado.HasValue && estado.Value > 0 ? (EstadoGeneral)estado.Value : null,
                    Grupo = new Grupo { GrupoID = grupoID.HasValue && grupoID.Value > 0 ? grupoID.Value : 0 }
                };

                var servicios = await _gestionarServicio.BuscarServiciosServicioAsync(servicioFiltro);

                var data = servicios.Select(s => new ServicioDetalleDTO
                {
                    ServicioID = s.ServicioID ?? 0,
                    Descripcion = s.Descripcion,
                    Grupo = s.Grupo.Descripcion,
                    Estado = s.Estado.ToString()
                }).ToList();

                return Ok(new { success = true, data });
            }
            catch (ExcepcionServicio ex)
            {
                if (ex.Message.Contains("no existe") ||
                    ex.Message.Contains("no coincide") ||
                    ex.Message.StartsWith(ExcepcionServicio.ERROR_ID_NO_ENCONTRADO))
                    return NotFound(new { success = false, message = ex.Message });

                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al realizar la búsqueda.", detail = ex.Message });
            }
        }


        // ----------------------- 3. EDITAR SERVICIO (PATCH /Servicio/editar) -----------------------

        [HttpPatch("editar")]
        public async Task<IActionResult> EditarServicio([FromBody] ServicioEditarDto dtoEditar)
        {
            try
            {
                await _gestionarServicio.EditarServicioServicioAsync(dtoEditar);

                return Ok(new { success = true, message = "Servicio actualizado con éxito." });
            }
            catch (ExcepcionServicio ex)
            {
                // 1. ID No Encontrado (404 Not Found)
                if (ex.Message.StartsWith(ExcepcionServicio.ERROR_ID_NO_ENCONTRADO))
                {
                    return NotFound(new { success = false, message = ex.Message });
                }
                // 2. Descripción Duplicada (409 Conflict)
                if (ex.Message.StartsWith(ExcepcionServicio.ERROR_DESCRIPCION_DUPLICADA))
                {
                    return Conflict(new { success = false, message = ex.Message });
                }

                // 3. Otros errores de edición (400 Bad Request)
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al editar el servicio.", detail = ex.Message });
            }
        }

        // ----------------------- 4. CAMBIAR ESTADO (PATCH /Servicio/cambiar-estado/{id}/{estado}) -----------------------

        [HttpPatch("cambiar-estado/{servicioID:int}/{estado:int}")]
        public async Task<IActionResult> CambiarEstadoServicio(int servicioID, int estado)
        {
            try
            {
                // El servicio ya valida el Enum antes de usarlo.
                await _gestionarServicio.CambiarEstadoServicioServicioAsync(servicioID, (Layer.Domain.Enums.EstadoGeneral)estado);

                return Ok(new { success = true, message = $"Estado del servicio ID {servicioID} cambiado a {estado} con éxito." });
            }
            catch (ExcepcionServicio ex)
            {
                // 1. ID No Encontrado (404 Not Found)
                if (ex.Message.StartsWith(ExcepcionServicio.ERROR_ID_NO_ENCONTRADO))
                {
                    return NotFound(new { success = false, message = ex.Message });
                }

                // 2. Estado inválido u otro error de negocio (400 Bad Request)
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error al cambiar el estado del servicio.", detail = ex.Message });
            }
        }
    }
}
