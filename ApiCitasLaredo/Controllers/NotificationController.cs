using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Microsoft.AspNetCore.Mvc;
using NotiBridge.Entities.DTOs;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController(GestionarNotification gestionarNotification) : ControllerBase
    {
        [HttpPost("crear")]
        public async Task<IActionResult> CrearNotification([FromBody] NotificationCreateDto dto)
        {
            if (dto == null)
                return BadRequest("El cuerpo de la solicitud no puede estar vacío.");

            try
            {
                int nNotificationCode = await gestionarNotification.CrearNotificationServicioAsync(dto);
                return Ok(new { NotificationCode = nNotificationCode, Message = "Notificación creada y enviada correctamente." });
            }
            catch (ExcepcionConsultorio ex)
            {
                // Aquí capturamos errores específicos del servicio
                return StatusCode(500, new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                // Captura cualquier otro error no previsto
                return StatusCode(500, new { Error = "Ocurrió un error inesperado.", Details = ex.Message });
            }
        }
    }
}
