using Layer.Domain.Enums;
using Layer.Domain.Validation;


namespace Layer.Domain.Entities
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public Rol Rol { get; set; } = new Rol();
        public string UsuarioNombre { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; } = new byte[32];
        public byte[] PasswordSalt { get; set; } = new byte[32];
        public string Correo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now.Date;
        public EstadoGeneral Estado { get; set; }

        public void ValidacionesUsuario()
        {
            ValidarRol();
            ValidarNombreUsuario();
            ValidarCorreo();
            ValidarEstado();
        }

        public void ValidacionesPacienteUsuario()
        {
            ValidarCorreo();
        }

        private void ValidarRol()
        {
            const string usuarioRol = "Rol del usuario";
            ValidadorPropiedad.ObjetoNulo(Rol, usuarioRol);
            if (Rol.RolID <= 0)
            {
                throw new ArgumentException($"El campo '{usuarioRol}' debe tener un ID válido");
            }
        }


        //Falta validar que el nombre de usuario no se repitan en la capa de servicio

        private void ValidarNombreUsuario()
        {
            const string nombreUsuario = "Usuario";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 150 caracteres)";
            ValidadorPropiedad.TextoNoVacio(UsuarioNombre, nombreUsuario);
            ValidadorPropiedad.LongitudMaxima(nombreUsuario, 150, nombreUsuario);
            ValidadorPropiedad.Formato(UsuarioNombre, PatronExpresion.LETRAS_NUMEROS_ESPACIO, mensajeInfraccion, nombreUsuario);
        }

        private void ValidarCorreo()
        {
            const string correoUsuario = "Correo del usuario";
            const string mensajeInfraccion = "Por favor, escribe un correo electrónico válido, ejemplo: aaa@dominio.com";
            ValidadorPropiedad.TextoNoVacio(Correo, correoUsuario);
            ValidadorPropiedad.LongitudMaxima(Correo, 150, correoUsuario);
            ValidadorPropiedad.Formato(Correo, PatronExpresion.EMAIL, mensajeInfraccion, correoUsuario);

        }

        private void ValidarEstado()
        {
            const string estadoUsuario = "Estado del usuario";
            // La validación ahora asegura que el valor de 'Estado' sea un miembro válido de EstadoGeneral
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoUsuario}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}