using System.Text.RegularExpressions;

namespace Layer.Domain.Validation
{
    public class ValidadorPropiedad
    {
        public static void TextoNoVacio(string? valor, string nombreCampo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"El campo '{nombreCampo}' no puede estar vacío.");
        }
        public static void LongitudExacta(string? valor, int longitudEsperada, string nombreCampo)
        {
            if (valor?.Length != longitudEsperada)
                throw new ArgumentException($"El campo '{nombreCampo}' debe tener exactamente {longitudEsperada} caracteres.");
        }
        public static void LongitudMaxima(string? valor, int maximo, string nombreCampo)
        {
            if (valor?.Length > maximo)
                throw new ArgumentException($"El campo '{nombreCampo}' no puede superar los {maximo} caracteres.");
        }
        public static void Formato(string? valor, string patron, string mensajeError, string nombreCampo)
        {
            try
            {
                if (!Regex.IsMatch(valor ?? "", patron, RegexOptions.None, TimeSpan.FromSeconds(1)))
                    throw new ArgumentException($"El campo '{nombreCampo}' tiene un formato inválido. {mensajeError}");
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException($"El patrón proporcionado para validar el campo '{nombreCampo}' es inválido. {ex.Message}", ex);
            }
            catch (RegexMatchTimeoutException)
            {
                throw new TimeoutException($"La validación del campo '{nombreCampo}' excedió el tiempo permitido.");
            }
        }
        public static void ObjetoNulo(Object? obj, string? nombreCampo)
        {
            if (obj == null) throw new ArgumentNullException($"El campo '{nombreCampo}' no puede ser nulo.");
        }
    }
}
