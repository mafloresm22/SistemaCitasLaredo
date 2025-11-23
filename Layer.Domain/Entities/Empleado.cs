using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Empleado
    {
        public int EmpleadoID { get; set; }
        public Usuario Usuario { get; set; } = new Usuario();
        public TipoDocumento TipoDocumento { get; set; } = new TipoDocumento();
        public Cargo Cargo { get; set; } = new Cargo();
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; } = DateTime.Now.Date;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now.Date;
        public EstadoEmpleado Estado { get; set; }
        public void ValidarEmpleado()
        {
            ValidarUsuario();
            ValidarTipoDocumento();
            ValidarNombres();
            ValidarNumeroDocumento();
            ValidarFechaNacimiento();
            ValidarSexo();
            ValidarTelefono();
            ValidarEstado();
        }

        private void ValidarUsuario()
        {
            const string pacienteUsuario = "Usuario del paciente";
            ValidadorPropiedad.ObjetoNulo(Usuario, pacienteUsuario);
            if (Usuario.UsuarioID <= 0)
            {
                throw new ArgumentException($"El campo '{pacienteUsuario}' debe tener un ID válido");
            }
        }

        private void ValidarTipoDocumento()
        {
            const string pacienteTipoDocumento = "Tipo de documento del paciente";
            ValidadorPropiedad.ObjetoNulo(TipoDocumento, pacienteTipoDocumento);
            if (TipoDocumento.TipoDocumentoID <= 0)
            {
                throw new ArgumentException($"El campo '{pacienteTipoDocumento}' debe tener un ID válido");
            }
        }
        private void ValidarNombres()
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
        private void ValidarNumeroDocumento()
        {
            const string numeroDocumentoPaciente = "Número de documento del paciente";
            ValidadorDocumento.ValidarPorTipoDocumento(
                NumeroDocumento,
                TipoDocumento.TipoDocumentoID,
                numeroDocumentoPaciente
            );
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
            const string estadoEmpleado = "Estado del empleado";
            if (!Enum.IsDefined(typeof(EstadoEmpleado), Estado))
            {
                throw new ArgumentException($"{estadoEmpleado}: El estado '{Estado}' no es un estado del empleado válido.");
            }
        }
    }
}
