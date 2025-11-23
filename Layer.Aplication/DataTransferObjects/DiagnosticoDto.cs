namespace Layer.Aplication.DataTransferObjects
{
    public class DiagnosticoDto
    {
    }

    public class DiagnosticoCrearDto
    {
        public int PacienteId { get; set; }
        public int CitaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public int Estado { get; set; }
    }

    public class DiagnosticoEditarDto
    {
        public int DiagnosticoId { get; set; }
        public int PacienteId { get; set; }
        public int CitaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class DiagnosticoListarDto
    {
        public int DiagnosticoId { get; set; }
        public int CitaId { get; set; }
        public int PacienteId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class DiagnosticoBuscarDto
    {
        public int DiagnosticoId { get; set; }
        public int CitaId { get; set; }
        public int PacienteId { get; set; }
        public string PacienteNombre { get; set; } = string.Empty;
        public string PacientePaterno { get; set; } = string.Empty;
        public string PacienteMaterno { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorNombre { get; set; } = string.Empty;
        public string DoctorPaterno { get; set; } = string.Empty;
        public string DoctorMaterno { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public int Estado { get; set; }
    }

    public enum EstadoDiagnosticoDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
