using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Paciente
    {
        public int PacienteID { get; set; }
        public Usuario Usuario { get; set; } = new Usuario();
        public TipoDocumento TipoDocumento { get; set; } = new TipoDocumento();
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string NumeroDocumento { get; set; } = string.Empty;
        public string NumeroHistoriaClinica { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public DivisionTerritorial DivisionTerritorial { get; set; } = new DivisionTerritorial();
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now.Date;
        public EstadoPaciente Estado { get; set; }

        public void ValidacionesPaciente()
        {
            //ValidarUsuario();
            ValidarTipoDocumento();
            ValidarNombre();
            ValidarFechaNacimiento();
            ValidarNumeroDocumento();
            ValidarNumeroHistoriaClinica();
            ValidarSexo();
            ValidarTelefono();
            ValidarEstado();
        }

        public void ValidacionesPacienteEditar()
        {
            ValidarTelefono();
            ValidarEstado();
        }

        //private void ValidarUsuario()
        //{
        //    const string pacienteUsuario = "Usuario del paciente";
        //    ValidadorPropiedad.ObjetoNulo(Usuario, pacienteUsuario);
        //    if (Usuario.UsuarioID <= 0)
        //    {
        //        throw new ArgumentException($"El campo '{pacienteUsuario}' debe tener un ID válido");
        //    }
        //}

        private void ValidarTipoDocumento()
        {
            const string pacienteTipoDocumento = "Tipo de documento del paciente";
            ValidadorPropiedad.ObjetoNulo(TipoDocumento, pacienteTipoDocumento);
            if (TipoDocumento.TipoDocumentoID <= 0)
            {
                throw new ArgumentException($"El campo '{pacienteTipoDocumento}' debe tener un ID válido");
            }
        }

        private void ValidarNombre()
        {
            const string nombrePaciente = "Nombre del paciente";
            const string paternoPaciente = "Apellido paterno del paciente";
            const string maternoPaciente = "Apellido materno del paciente";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 50 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Nombres, nombrePaciente);
            ValidadorPropiedad.TextoNoVacio(Paterno, paternoPaciente);
            ValidadorPropiedad.TextoNoVacio(Materno, maternoPaciente);
            ValidadorPropiedad.LongitudMaxima(Nombres, 50, nombrePaciente);
            ValidadorPropiedad.LongitudMaxima(Paterno, 50, paternoPaciente);
            ValidadorPropiedad.LongitudMaxima(Materno, 50, maternoPaciente);
            ValidadorPropiedad.Formato(Nombres, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, nombrePaciente);

        }

        private void ValidarFechaNacimiento()
        {
            const string fechaNacimientoPaciente = "Fecha de nacimiento del paciente";
            if (FechaNacimiento >= DateTime.Now.Date)
            {
                throw new ArgumentException($"El campo '{fechaNacimientoPaciente}' debe ser una fecha pasada.");
            }
            DateTime fechaLimite = DateTime.Today.AddYears(-110);
            if (FechaNacimiento < fechaLimite)
            {
                throw new ArgumentException($"El campo '{fechaNacimientoPaciente}' no puede ser mayor a 110 años atrás.");
            }
        }

        //Falta validar que el DNI y HC no se repitan en la capa de servicio

        private void ValidarNumeroDocumento()
        {
            const string numeroDocumentoPaciente = "Número de documento del paciente";
            ValidadorDocumento.ValidarPorTipoDocumento(
                NumeroDocumento,
                TipoDocumento.TipoDocumentoID,
                numeroDocumentoPaciente
            );
        }

        private void ValidarNumeroHistoriaClinica()
        {
            const string numeroHistoriaClinicaPaciente = "Número de historia clínica del paciente";
            const string mensajeInfraccion = "Solo puedes usar letras, números y guiones (máximo 20 caracteres)";
            ValidadorPropiedad.TextoNoVacio(NumeroHistoriaClinica, numeroHistoriaClinicaPaciente);
            ValidadorPropiedad.LongitudMaxima(NumeroHistoriaClinica, 20, numeroHistoriaClinicaPaciente);
            ValidadorPropiedad.Formato(NumeroHistoriaClinica, @"^[A-Za-z0-9\-]+$", mensajeInfraccion, numeroHistoriaClinicaPaciente);

        }

        private void ValidarSexo()
        {
            const string nombreCampo = "Sexo";

            if (Sexo != 'M' && Sexo != 'F' && Sexo != 'm' && Sexo != 'f')
            {
                throw new ArgumentException($"El campo '{nombreCampo}' debe ser 'M' (Masculino) o 'F' (Femenino).");
            }

            // Normalizar a mayúscula
            Sexo = char.ToUpper(Sexo);
        }
        private void ValidarTelefono()
        {
            const string telefonoPaciente = "Teléfono del paciente";
            const string mensajeInfraccion = "Debes ingresar exactamente 9 dígitos numéricos.";
            ValidadorPropiedad.TextoNoVacio(Telefono, telefonoPaciente);
            ValidadorPropiedad.LongitudExacta(Telefono, 9, telefonoPaciente);
            ValidadorPropiedad.Formato(Telefono, PatronExpresion.NUMERICO, mensajeInfraccion, telefonoPaciente);
        }
        private void ValidarEstado()
        {
            const string estadoPaciente = "Estado del paciente";
            if (!Enum.IsDefined(typeof(EstadoPaciente), Estado))
            {
                throw new ArgumentException($"{estadoPaciente}: El estado '{Estado}' no es un estado de paciente válido.");
            }
        }

        // Método auxiliar para obtener información del documento
        public string ObtenerFormatoDocumentoEsperado()
        {
            return ValidadorDocumento.ObtenerFormatoEsperado(TipoDocumento?.TipoDocumentoID ?? 0);
        }

        public string ObtenerNombreTipoDocumento()
        {
            return ValidadorDocumento.ObtenerNombreTipoDocumento(TipoDocumento?.TipoDocumentoID ?? 0);
        }

        public class PacienteRegistroMovilResponse
        {
            public bool Success { get; set; } // Mapea 1 o 0 de SQL
            public string Message { get; set; } = string.Empty;
            public int? UsuarioID { get; set; } // Puede ser NULL en caso de error
            public string? UsuarioNombre { get; set; }
            public int? PacienteID { get; set; } // Puede ser NULL en caso de error
            public int? ErrorNumber { get; set; } // Para capturar el error de CATCH en SQL
        }
    }
}
