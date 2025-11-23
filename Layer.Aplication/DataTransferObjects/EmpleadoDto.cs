namespace Layer.Aplication.DataTransferObjects
{
    internal class EmpleadoDto
    {
    }

    public class EmpleadoCrearDto
    {
        public int TipoDocumentoID { get; set; }
        public int CargoID { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; } = DateTime.Now.Date;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now.Date;
        public int Estado { get; set; }
    }

    public class EmpleadoEditarDto
    {
        public int EmpleadoID { get; set; }
        public int TipoDocumentoID { get; set; }
        public int CargoID { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; } = DateTime.Now.Date;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
    }

    public class EmpleadoBuscarDto
    {
        public int EmpleadoID { get; set; }
        public int UsuarioID { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; } = DateTime.Now.Date;
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public int Estado { get; set; }

    }

    public class EmpleadoListarDto
    {
        public int EmpleadoID { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; } = DateTime.Now.Date;
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
    }
    public enum EstadoEmpleadoDto
    {
        EmpleadoActivo = 21,
        EmpleadoInactivo = 22,
        EmpleadoLicenciaEnfermedad = 23,
        EmpleadoLicenciaMaternidad = 24,
        EmpleadoLicenciaPaternidad = 25,
        EmpleadoLicenciaFallecimiento = 26,
        EmpleadoVacaciones = 27
    }
}
