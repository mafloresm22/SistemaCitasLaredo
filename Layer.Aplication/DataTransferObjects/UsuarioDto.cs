namespace Layer.Aplication.DataTransferObjects
{
    public class UsuarioDto
    {
    }

    public class UsuarioCrearDto
    {
        public int RolId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now.Date;
        public string Contrasena { get; set; } = string.Empty;  // Solo texto plano
        public int Estado { get; set; }
    }

    public class UsuarioEditarDto
    {
        public int UsuarioId { get; set; }
        public int RolID { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        // Solo se envía en caso de querer cambiar la contraseña
        public string? Contrasena { get; set; }
    }

    public class UsuarioListarDto
    {
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }
    public class UsuarioBuscarDto
    {
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public int Estado { get; set; }
    }

    public class UsuarioLoginDto
    {
        public string UsuarioNombre { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UsuarioAutenticadoPacienteDto
    {
        public int UsuarioId { get; set; }
        public int PacienteId { get; set; }

    }
    public class UsuarioAutenticadoDto
    {
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; } = new byte[32];
        public byte[] PasswordSalt { get; set; } = new byte[32];
        public int RolId { get; set; }
        public string RolDescripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public enum EstadoUsuarioDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
