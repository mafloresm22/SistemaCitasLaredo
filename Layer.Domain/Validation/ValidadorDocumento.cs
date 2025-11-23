using System.Text.RegularExpressions;

namespace Layer.Domain.Validation
{
    public class ValidadorDocumento
    {
        public static void ValidarPorTipoDocumento(string numeroDocumento, int tipoDocumentoId, string nombreCampo = "Número de Documento")
        {
            // Primero validar que no esté vacío (excepto para Sin Documento)
            if (tipoDocumentoId != 7) // 7 = Sin Documento
            {
                ValidadorPropiedad.TextoNoVacio(numeroDocumento, nombreCampo);
            }

            // Normalizar el texto (quitar espacios y convertir a mayúsculas)
            string numeroNormalizado = numeroDocumento?.Trim().ToUpper() ?? "";

            switch (tipoDocumentoId)
            {
                case 1: // DNI
                    ValidarDNI(numeroNormalizado, nombreCampo);
                    break;

                case 2: // Carnet de Extranjería
                    ValidarCarnetExtranjeria(numeroNormalizado, nombreCampo);
                    break;

                case 3: // Pasaporte
                    ValidarPasaporte(numeroNormalizado, nombreCampo);
                    break;

                case 4: // Permiso Temporal de Permanencia
                    ValidarPTP(numeroNormalizado, nombreCampo);
                    break;

                case 5: // Cédula de Identidad
                    ValidarCedulaIdentidad(numeroNormalizado, nombreCampo);
                    break;

                case 6: // Partida de Nacimiento
                    ValidarPartidaNacimiento(numeroNormalizado, nombreCampo);
                    break;

                case 7: // Sin Documento
                    ValidarSinDocumento(numeroNormalizado, nombreCampo);
                    break;

                default:
                    throw new ArgumentException($"Tipo de documento no válido para el campo '{nombreCampo}'.");
            }
        }

        private static void ValidarDNI(string numero, string nombreCampo)
        {
            const string mensajeFormato = "El DNI debe tener exactamente 8 dígitos";

            ValidadorPropiedad.LongitudExacta(numero, 8, nombreCampo);
            ValidadorPropiedad.Formato(numero, PatronExpresion.DNI_PERUANO, mensajeFormato, nombreCampo);

            // Validar que no sean todos números iguales
            if (Regex.IsMatch(numero, @"^(\d)\1{7}$"))
            {
                throw new ArgumentException($"El campo '{nombreCampo}' no puede tener todos los dígitos iguales.");
            }
        }

        private static void ValidarCarnetExtranjeria(string numero, string nombreCampo)
        {
            const string mensajeFormato = "El Carnet de Extranjería debe tener 9 dígitos o el formato: 1 letra + 8 dígitos (ej: 123456789 o A12345678)";

            if (numero.Length != 9)
            {
                throw new ArgumentException($"El campo '{nombreCampo}' debe tener exactamente 9 caracteres.");
            }

            ValidadorPropiedad.Formato(numero, PatronExpresion.CARNET_EXTRANJERIA, mensajeFormato, nombreCampo);
        }

        private static void ValidarPasaporte(string numero, string nombreCampo)
        {
            const string mensajeFormato = "El Pasaporte debe tener entre 6 y 9 caracteres alfanuméricos (ej: ABC123456)";

            if (numero.Length < 6 || numero.Length > 9)
            {
                throw new ArgumentException($"El campo '{nombreCampo}' debe tener entre 6 y 9 caracteres.");
            }

            ValidadorPropiedad.Formato(numero, PatronExpresion.PASAPORTE, mensajeFormato, nombreCampo);
        }

        private static void ValidarPTP(string numero, string nombreCampo)
        {
            const string mensajeFormato = "El PTP debe tener 9 dígitos o el formato: 1 letra + 8 dígitos (ej: 123456789 o P12345678)";

            if (numero.Length != 9)
            {
                throw new ArgumentException($"El campo '{nombreCampo}' debe tener exactamente 9 caracteres.");
            }

            ValidadorPropiedad.Formato(numero, PatronExpresion.PTP, mensajeFormato, nombreCampo);
        }

        private static void ValidarCedulaIdentidad(string numero, string nombreCampo)
        {
            const string mensajeFormato = "La Cédula de Identidad debe tener entre 8 y 12 dígitos (ej: 12345678901)";

            if (numero.Length < 8 || numero.Length > 12)
            {
                throw new ArgumentException($"El campo '{nombreCampo}' debe tener entre 8 y 12 caracteres.");
            }

            ValidadorPropiedad.Formato(numero, PatronExpresion.CEDULA_IDENTIDAD, mensajeFormato, nombreCampo);
        }

        private static void ValidarPartidaNacimiento(string numero, string nombreCampo)
        {
            const string mensajeFormato = "La Partida de Nacimiento debe tener entre 4 y 20 caracteres alfanuméricos, puede incluir guiones y espacios (ej: PN-2023-001234)";

            if (numero.Length < 4 || numero.Length > 20)
            {
                throw new ArgumentException($"El campo '{nombreCampo}' debe tener entre 4 y 20 caracteres.");
            }

            ValidadorPropiedad.Formato(numero, PatronExpresion.PARTIDA_NACIMIENTO, mensajeFormato, nombreCampo);
        }

        private static void ValidarSinDocumento(string numero, string nombreCampo)
        {
            const string mensajeFormato = "Para 'Sin Documento' deje el campo vacío, escriba 'SIN DOCUMENTO' o 'S/D'";

            ValidadorPropiedad.Formato(numero, PatronExpresion.SIN_DOCUMENTO, mensajeFormato, nombreCampo);
        }

        // Método para obtener el formato esperado según el tipo de documento
        public static string ObtenerFormatoEsperado(int tipoDocumentoId)
        {
            return tipoDocumentoId switch
            {
                1 => "8 dígitos (ej: 12345678)",
                2 => "9 dígitos o 1 letra + 8 dígitos (ej: 123456789 o A12345678)",
                3 => "6-9 caracteres alfanuméricos (ej: ABC123456)",
                4 => "9 dígitos o 1 letra + 8 dígitos (ej: 123456789 o P12345678)",
                5 => "8-12 dígitos (ej: 12345678901)",
                6 => "4-20 caracteres alfanuméricos (ej: PN-2023-001234)",
                7 => "Dejar vacío o escribir 'SIN DOCUMENTO'",
                _ => "Formato no definido"
            };
        }

        // Método para obtener el nombre del tipo de documento
        public static string ObtenerNombreTipoDocumento(int tipoDocumentoId)
        {
            return tipoDocumentoId switch
            {
                1 => "Documento Nacional de Identidad",
                2 => "Carnet de Extranjería",
                3 => "Pasaporte",
                4 => "Permiso Temporal de Permanencia",
                5 => "Cédula de Identidad",
                6 => "Partida de Nacimiento",
                7 => "Sin Documento",
                _ => "Tipo de documento desconocido"
            };
        }
    }
}
