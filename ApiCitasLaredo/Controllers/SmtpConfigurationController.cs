using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Microsoft.AspNetCore.Mvc;
using NotiBridge.Entities.DTOs;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SmtpConfigurationController(GestionarSmtpConfiguration gestionarSmtpConfiguration) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CrearSmtpConfiguration([FromBody] SmtpConfigurationCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Datos inválidos.",
                    errors = ModelState.Values.SelectMany(x => x.Errors)
                                .Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var id = await gestionarSmtpConfiguration.CrearSmtpConfigurationServicioAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = "Configuración SMTP creada correctamente.",
                    data = new { id }
                });
            }
            catch (ExcepcionConsultorio ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error interno del servidor.",
                    detail = ex.Message
                });
            }
        }

        [HttpGet("{nSmtpConfCode:int}")]
        public async Task<IActionResult> ObtenerSmtpConfiguration(int nSmtpConfCode)
        {
            try
            {
                var result = await gestionarSmtpConfiguration.ObtenerSmtpConfigurationServicioAsync(nSmtpConfCode);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"No se encontró configuración SMTP con ID {nSmtpConfCode}."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Configuración SMTP obtenida correctamente.",
                    data = result
                });
            }
            catch (ExcepcionConsultorio ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error interno del servidor.",
                    detail = ex.Message
                });
            }
        }
    }
}
