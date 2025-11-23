namespace Layer.Aplication.DataTransferObjects
{
    public class DoctorDto
    {
    }
    public class DoctorCrearDto
    {
        public int EspecialidadId { get; set; }
        public int TipoDocumentoId { get; set; }
        public int TipoContratoId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public int Estado { get; set; }

    }

    public class DoctorEditarDto
    {
        public int DoctorId { get; set; }
        public int EspecialidadId { get; set; }
        public int TipoDocumentoId { get; set; }
        public int TipoContratoId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
    }

    public class DoctorListarDto
    {
        public int DoctorId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public string TipoContrato { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
    }

    public class DoctorListarPorEspecialidadDto
    {
        public int DoctorId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
    }

    public class DoctorBuscarDto
    {
        public int DoctorId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public string TipoContrato { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public int Estado { get; set; }

    }

    public enum EstadoDoctorDto
    {
        DoctorActivo = 1,
        DoctorInactivo = 2,
        DoctorLicenciaEnfermedad = 3,
        DoctorLicenciaMaternidad = 4,
        DoctorLicenciaPaternidad = 5,
        DoctorLicenciaFallecimiento = 6,
        DoctorLicenciaViolencia = 7,
        DoctorVacaciones = 8
    }
}
