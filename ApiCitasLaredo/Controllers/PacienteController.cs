using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PacienteController(GestionarPaciente gestionarPaciente) : ControllerBase
    {
        private readonly GestionarPaciente _gestionarPaciente = gestionarPaciente;

        [HttpPost("activar-cuenta")]
        public async Task<IActionResult> ActivarCuentaMovil([FromBody] PacienteActivacionMovilDto dtoActivacion)
        {
            try
            {
                var resultado = await _gestionarPaciente.ActivarPacienteMovilServicioAsync(dtoActivacion);

                // 200 OK con los datos de acceso generados
                return Ok(new
                {
                    success = true,
                    mensaje = "Cuenta de paciente activada exitosamente.",
                    usuarioId = resultado.UsuarioID,
                    usuarioNombre = resultado.UsuarioNombre,
                    pacienteId = resultado.PacienteID
                });
            }
            catch (ExcepcionPaciente ex)
            {
                // Manejo de errores de negocio:
                // El servicio ya devuelve el mensaje específico del error (ej. Paciente no encontrado, Cuenta ya activada, Correo duplicado).
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                // 500 Error interno del servidor
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor durante la activación de la cuenta." });
            }
        }

        [HttpPost("registrar-paciente-dependiente-responsable")]
        public async Task<IActionResult> RegistrarPacienteDependienteResponsable(
            [FromBody] PacienteActivaciondDependienteResponsableMovilDto dtoActivacion)
        {
            try
            {
                if (dtoActivacion == null)
                    return BadRequest(new { success = false, mensaje = "La solicitud está vacía." });

                var resultado = await _gestionarPaciente.RegistrarPacienteDependienteResponsableServicio(dtoActivacion);

                return Ok(new
                {
                    success = true,
                    mensaje = "Paciente dependiente registrado correctamente.",
                    pacienteId = resultado.PacienteID,
                    usuarioId = resultado.UsuarioID,
                    usuarioNombre = resultado.UsuarioNombre
                });
            }
            catch (ExcepcionPaciente ex)
            {
                // Errores de negocio (SP, validaciones, reglas del dominio)
                return Conflict(new
                {
                    success = false,
                    mensaje = ex.Message
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    success = false,
                    mensaje = "Error interno del servidor al registrar el paciente dependiente."
                });
            }
        }


        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarPaciente(
            [FromQuery] int? pacienteId = null,
            [FromQuery] string? numeroDocumento = null,
            [FromQuery] string? historiaClinica = null,
            [FromQuery] EstadoPaciente? estado = null)
        {
            try
            {
                var paciente = await _gestionarPaciente.BuscarPacienteServicioAsync(pacienteId, numeroDocumento, historiaClinica, estado);
                return Ok(paciente);
            }
            catch (ExcepcionPaciente ex)
            {
                string[] notFoundMessages = new[]
                {
                    ExcepcionPaciente.ERROR_DE_BUSQUEDA,
                    ExcepcionPaciente.ERROR_DE_VISUALIZACION
                };

                if (notFoundMessages.Contains(ex.Message))
                {
                    return NotFound(new { Error = ex.Message });
                }
                return BadRequest(new { Error = ex.Message }); // 400 Bad Request
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpGet("buscar-para-registro")]
        public async Task<IActionResult> BuscarPacienteParaRegistro(
            [FromQuery] string? numeroDocumento = null,
            [FromQuery] string? numeroHistoriaClinica = null,
            [FromQuery] DateTime? fechaNacimiento = null)
        {
            try
            {
                // 1. Llama al servicio de la Capa de Aplicación (Capa 2)
                var pacientes = await _gestionarPaciente.BuscarPacienteParaRegistroServicioAsync(
                    numeroDocumento,
                    numeroHistoriaClinica,
                    fechaNacimiento);

                // 2. Retorna los resultados (200 OK)
                return Ok(pacientes);
            }
            catch (ExcepcionPaciente ex)
            {
                // Manejo de excepciones de negocio
                string[] notFoundMessages = new[]
                {
            // La excepción lanzada cuando no se encuentran pacientes en el servicio.
            ExcepcionPaciente.ERROR_DE_BUSQUEDA
        };

                if (notFoundMessages.Contains(ex.Message))
                {
                    // 404 Not Found si no se encuentra el paciente
                    return NotFound(new { Error = ex.Message });
                }

                // 400 Bad Request para otras excepciones de negocio (ej. validaciones, datos incorrectos)
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                // Manejo de errores internos no esperados (500 Internal Server Error)
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }


        [HttpPost("crear")]
        public async Task<IActionResult> CrearPaciente([FromBody] PacienteCrearDto dtoPacienteCrear)
        {
            try
            {
                var id = await _gestionarPaciente.CrearPacienteServicioAsync(dtoPacienteCrear);

                return CreatedAtAction(
                    nameof(BuscarPaciente),
                    new { numeroDocumento = dtoPacienteCrear.NumeroDocumento, historiaClinica = dtoPacienteCrear.NumeroHistoriaClinica },
                    new
                    {
                        success = true,
                        Message = "Paciente creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionPaciente ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor." });
            }
        }


        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarPaciente(int id, [FromBody] PacienteEditarDto dtoPacienteEditar)
        {
            dtoPacienteEditar.PacienteId = id;
            try
            {
                await _gestionarPaciente.EditarPacienteServicioAsync(dtoPacienteEditar);
                return Ok(new { success = true, mensaje = "Paciente editado con éxito." });
            }
            catch (ExcepcionPaciente ex)
            {
                if (ex.Message == ExcepcionPaciente.ERROR_DE_BUSQUEDA)
                {
                    return NotFound(new { success = false, mensaje = ex.Message });
                }
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message, Pila = ex.StackTrace });
            }
        }

        [HttpPut("editar-movil")]
        public async Task<IActionResult> EditarPacienteMovil([FromBody] PacienteEditarMovilDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = await _gestionarPaciente.EditarPacienteMovilAsync(dto);

                if (resultado)
                    return Ok(new { message = "Paciente actualizado correctamente." });

                return BadRequest(new { message = "No se pudo actualizar el paciente." });
            }
            catch (ExcepcionPaciente ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor." });
            }
        }


        [HttpPatch("cambiar-estado/{pacienteId}/{estado}")]
        public async Task<IActionResult> EliminarPaciente(int pacienteId, EstadoPaciente estado)
        {
            try
            {
                await _gestionarPaciente.CambiarEstadoPacienteServicioAsync(pacienteId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new { success = true, mensaje = $"Paciente cambiado a {estadoTexto} con éxito." });
            }
            catch (ExcepcionPaciente ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno del servidor.", ex });
            }
        }

        [HttpGet("listarPacientesPorEstado/{estado}")]
        public async Task<IActionResult> ListarPacientesPorEstado(EstadoPaciente estado)
        {
            try
            {
                var pacientes = await _gestionarPaciente.ListarPacientesPorEstadoServicioAsync(estado);
                return Ok(pacientes);
            }
            catch (ExcepcionPaciente ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPost("asignar-responsable")]
        public async Task<IActionResult> AsignarResponsable([FromBody] RegistrarResponsablePacienteDto dto)
        {
            try
            {
                await _gestionarPaciente.RegistrarResponsablePacienteAsync(dto);
                // 201 Created (o 200 OK)
                return StatusCode(201, new { Message = "Relación de responsable-paciente registrada exitosamente." });
            }
            catch (ExcepcionPaciente ex)
            {
                // 400 Bad Request para errores de validación, negocio y los THROW del SP
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                // 500 Internal Server Error
                return StatusCode(500, new { Error = "Error interno del servidor.", Detalle = ex.Message });
            }
        }
    }
}
