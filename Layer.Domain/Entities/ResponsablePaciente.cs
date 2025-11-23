using Layer.Domain.Enums;

namespace Layer.Domain.Entities
{
    public class ResponsablePaciente
    {
        public Usuario Usuario { get; set; } = new Usuario();
        public Paciente Paciente { get; set; } = new Paciente();
        public string Parentesco { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }

        public class PacienteACargo
        {
            public int PacienteID { get; set; }
            public string Paterno { get; set; } = string.Empty;
            public string Materno { get; set; } = string.Empty;
            public string Nombres { get; set; } = string.Empty;

        }
    }
}
