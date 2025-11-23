using Layer.Aplication.DataTransferObjects;
using Layer.Aplication.Exceptions;
using Layer.Aplication.Services;
using Layer.Domain.Enums; // [Cita: SistemaCitasLaredo/Layer.Domain/Enums/EstadoGeneral.cs] Se necesita para usar el enum de estados
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiCitasLaredo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController(GestionarUsuario gestionarUsuario) : ControllerBase
    {
        private readonly GestionarUsuario _gestionarUsuario = gestionarUsuario;

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarUsuario(
            [FromQuery] int? usuarioId = null,
            [FromQuery] string? nombreUsuario = null,
            [FromQuery] EstadoGeneral? estado = null)
        {
            try
            {
                var usuarios = await _gestionarUsuario.BuscarUsuariosServicioAsync(usuarioId, nombreUsuario, estado);
                return Ok(usuarios);
            }
            catch (ExcepcionUsuario ex)
            {
                // 1. Errores de "No Encontrado" (404 Not Found)
                string[] notFoundMessages = new[]
                {
                    ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO,
                    ExcepcionUsuario.ERROR_DE_VISUALIZACION_USUARIO
                };

                if (notFoundMessages.Contains(ex.Message))
                {
                    return NotFound(new { Error = ex.Message });
                }

                return BadRequest(new { Error = ex.Message }); // 400 Bad Request
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPost("crear")]
        public async Task<IActionResult> CrearUsuario([FromBody] UsuarioCrearDto dtoUsuarioCrear)
        {
            try
            {
                var id = await _gestionarUsuario.CrearUsuarioServicioAsync(dtoUsuarioCrear);
                return CreatedAtAction(
                    nameof(BuscarUsuario),
                    new { nombreUsuario = dtoUsuarioCrear.UsuarioNombre },
                    new
                    {
                        success = true,
                        Message = "Usuario creado con éxito.",
                        id
                    });
            }
            catch (ExcepcionUsuario ex)
            {
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpPatch("editar/{id}")]
        public async Task<IActionResult> EditarUsuario(int id, [FromBody] UsuarioEditarDto dtoUsuarioEditar)
        {
            dtoUsuarioEditar.UsuarioId = id;
            try
            {
                await _gestionarUsuario.EditarUsuarioServicioAsync(dtoUsuarioEditar);
                return Ok(new
                {
                    success = true,
                    Message = "Usuario editado con éxito."
                });
            }
            catch (ExcepcionUsuario ex)
            {
                if (ex.Message == ExcepcionUsuario.ERROR_DE_BUSQUEDA_USUARIO)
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

        [HttpPatch("cambiar-estado/{usuarioId}/{estado}")]
        public async Task<IActionResult> CambiarEstadoUsuario(int usuarioId, [FromRoute] EstadoGeneral estado) // CORRECCIÓN 3: Uso del enum
        {
            try
            {
                await _gestionarUsuario.CambiarEstadoUsuarioServicioAsync(usuarioId, estado);
                string estadoTexto = estado.ToString();
                return Ok(new
                {
                    success = true,
                    Message = $"El estado del usuario se ha cambiado a {estadoTexto} con éxito"
                });
            }
            catch (ExcepcionUsuario ex)
            {
                return Conflict(new { success = false, mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor." });
            }
        }

        [HttpGet("listarUsuariosPorEstado/{estado}")]
        public async Task<IActionResult> ListarUsuariosActivos(EstadoGeneral estado)
        {
            try
            {
                var usuarios = await _gestionarUsuario.ListarUsuariosPorEstadoServicioAsync(estado);
                return Ok(usuarios);
            }
            catch (ExcepcionUsuario ex)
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

        [HttpPost("login")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(UsuarioAutenticadoDto))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDto dto)
        {
            try
            {
                // 1. Validaciones básicas de entrada
                if (string.IsNullOrEmpty(dto.UsuarioNombre) || string.IsNullOrEmpty(dto.Password))
                {
                    return BadRequest(new { Error = "El nombre de usuario y la contraseña son requeridos." });
                }

                // 2. Llamada al servicio
                var usuario = await _gestionarUsuario.LoginServicioAsync(dto);

                // 3. Retorno de éxito
                return Ok(usuario);
            }
            catch (ExcepcionUsuario ex)
            {
                // Captura errores de credenciales (400 Bad Request)
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor durante el login." });
            }
        }
        [HttpPost("login-paciente-movil")]
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(UsuarioAutenticadoPacienteDto))]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> LoginPaciente([FromBody] UsuarioLoginDto dto)
        {
            try
            {
                // 1. Validaciones básicas de entrada
                if (string.IsNullOrEmpty(dto.UsuarioNombre) || string.IsNullOrEmpty(dto.Password))
                {
                    return BadRequest(new { Error = "El nombre de usuario y la contraseña son requeridos." });
                }

                // 2. Llamada al servicio
                var usuario = await _gestionarUsuario.LoginPacienteServicioAsync(dto);

                // 3. Retorno de éxito
                return Ok(usuario);
            }
            catch (ExcepcionUsuario ex)
            {
                // Captura errores de credenciales (400 Bad Request)
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Error interno del servidor durante el login." });
            }
        }
    }
}