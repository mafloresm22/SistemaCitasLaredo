using Layer.Aplication.Exceptions;
using System.Text.Json;

namespace ApiCitasLaredo.Middleware
{
    public class ManejoErrores
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ManejoErrores> _logger;
        private readonly IWebHostEnvironment _env;

        public ManejoErrores(RequestDelegate next, ILogger<ManejoErrores> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context); // continuar con el siguiente middleware o controlador
            }
            catch (ExcepcionCargo ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionCita ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionConsultorio ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionDiagnostico ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionDoctor ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionDoctorConsultorioHorario ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionEmpleado ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionEspecialidad ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionHorario ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionMotivoConsulta ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionPaciente ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionPeriodo ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionRol ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionTipoConsulta ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionTipoDocumento ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (ExcepcionUsuario ex)
            {
                _logger.LogWarning(ex, "Excepción de negocio capturada.");
                await ManejarExcepcionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excepción no controlada.");
                var mensaje = _env.IsDevelopment() ? ex.Message : "Ha ocurrido un error inesperado.";
                await ManejarExcepcionAsync(context, mensaje, StatusCodes.Status500InternalServerError);
            }
        }

        private static async Task ManejarExcepcionAsync(HttpContext context, string mensaje, int codigoEstado)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = codigoEstado;

            var respuesta = new
            {
                success = false,
                error = new
                {
                    message = mensaje
                }
            };

            var json = JsonSerializer.Serialize(respuesta);
            await context.Response.WriteAsync(json);
        }
    }
}
