using Layer.Domain.Enums;

namespace Layer.Aplication.DataTransferObjects
{
    public class ResponsablePacienteDto
    {
    }

    public class ResponsablePacienteCrearEditarDto
    {
        public int ResponsableUsuarioId { get; set; } // Usuario.UsuarioID (Responsable)
        public int PacienteACargoId { get; set; }     // Paciente.PacienteID (Dependiente)
        public string? Parentesco { get; set; }
        public EstadoGeneral Estado { get; set; }
    }

    public class ResponsablePacienteBuscarDto
    {
        public int ResponsableUsuarioId { get; set; }
        public string ResponsableUsuarioNombre { get; set; } = string.Empty;
        public int PacienteACargoId { get; set; }
        public string PacienteNombreCompleto { get; set; } = string.Empty;
        public string? Parentesco { get; set; }
        public int Estado { get; set; }
    }

    public class PacienteACargoDto
    {
        public int PacienteID { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
       
    }
}
