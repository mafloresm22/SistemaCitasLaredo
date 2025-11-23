using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Microsoft.AspNetCore.Mvc;
using NotiBridge.Entities.DTOs;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountTypeController(GestionarAccountType gestionAccountType) : ControllerBase
    {
        [HttpPost()]
        public async Task<IActionResult> CrearAccountType([FromBody] AccountTypeCreateDto accountTypeCrearDto)
        {
            try
            {
                var id = await gestionAccountType.CrearAccountTypeServicioAsync(accountTypeCrearDto);
                return Ok(new
                {
                    success = true,
                    message = "Tipo de cuenta creado correctamente.",
                    data = new { id }
                });
            }
            catch (ExcepcionConsultorio ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }
    }
}
