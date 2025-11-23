using Layer.Domain.Enums;
using Layer.Domain.Validation;


namespace Layer.Domain.Entities
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public Usuario Usuario { get; set; } = new Usuario();
        public Especialidad Especialidad { get; set; } = new Especialidad();
        public TipoDocumento TipoDocumento { get; set; } = new TipoDocumento();
        public TipoContrato TipoContrato { get; set; } = new TipoContrato();
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public EstadoDoctor Estado { get; set; }

        public class DoctorBusquedaPorNombre
        {
            public int DoctorID { get; set; }
            public string NombreCompleto { get; set; } = string.Empty;  
        }

        public void ValidacionesDoctor()
        {
            ValidarNombre();
            ValidarTipoDocumento();
            ValidarTelefono();
            ValidarSexo();
            ValidarEstado();
            ValidarEspecialidad();
            ValidarUsuario();
        }

        public void ValidacionesEditarDoctor()
        {
            ValidarNombre();
            ValidarTipoDocumento();
            ValidarTelefono();
            ValidarSexo();
            ValidarEstado();
            ValidarEspecialidad();
        }
        //validar nombres -> no vacios, no max de 50 caracteres, 
        private void ValidarNombre()
        {
            const string nombreDoctor = "Nombre del doctor(a)";
            const string paternoDoctor = "Apellido paterno del doctor(a)";
            const string maternoDoctor = "Apellido materno del doctor(a)";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 50 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Nombres, nombreDoctor);
            ValidadorPropiedad.TextoNoVacio(Paterno, paternoDoctor);
            ValidadorPropiedad.TextoNoVacio(Materno, maternoDoctor);
            ValidadorPropiedad.LongitudMaxima(Nombres, 50, nombreDoctor);
            ValidadorPropiedad.LongitudMaxima(Paterno, 50, paternoDoctor);
            ValidadorPropiedad.LongitudMaxima(Materno, 50, maternoDoctor);
            ValidadorPropiedad.Formato(Nombres, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, nombreDoctor);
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
        //validar telefono -> no mas a 9 caracteres, no se debe repetir en la capa de servicio
        private void ValidarTelefono()
        {
            const string telefonoDoctor = "Teléfono del doctor(a)";
            const string mensajeInfraccion = "Debes ingresar exactamente 9 dígitos numéricos.";
            ValidadorPropiedad.TextoNoVacio(Telefono, telefonoDoctor);
            ValidadorPropiedad.LongitudExacta(Telefono, 9, telefonoDoctor);
            ValidadorPropiedad.Formato(Telefono, PatronExpresion.NUMERICO, mensajeInfraccion, telefonoDoctor);
        }

        //validar sexo -> formato correcto (M,F) Y NO VACIO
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

        private void ValidarEstado()
        {
            const string estadoDoctor = "Estado del doctor";
            if (!Enum.IsDefined(typeof(EstadoDoctor), Estado))
            {
                throw new ArgumentException($"{estadoDoctor}: El estado '{Estado}' no es un estado del Doctor válido.");
            }
        }


        private void ValidarEspecialidad()
        {
            const string especialidadDoctor = "Especialidad del doctor(a)";
            ValidadorPropiedad.ObjetoNulo(Especialidad, especialidadDoctor);
            if (Especialidad.EspecialidadID <= 0)
            {
                throw new ArgumentException($"El campo '{especialidadDoctor}' debe tener un ID válido");
            }
        }
        private void ValidarUsuario()
        {
            const string usuarioDoctor = "Usuario del doctor(a)";
            ValidadorPropiedad.ObjetoNulo(Usuario, usuarioDoctor);
            if (Usuario.UsuarioID <= 0)
            {
                throw new ArgumentException($"El campo '{usuarioDoctor}' debe tener un ID válido");
            }
        }
    }
}
