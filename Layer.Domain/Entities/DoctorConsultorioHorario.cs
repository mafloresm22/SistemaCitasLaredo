using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class DoctorConsultorioHorario
    {
        public int DoctorConsultorioHorarioID { get; set; }
        public Consultorio Consultorio { get; set; } = new Consultorio();
        public Horario Horario { get; set; } = new Horario();
        public Calendario Calendario { get; set; } = new Calendario();
        public EstadoGeneral Estado { get; set; }
        public Doctor Doctor { get; set; }

        public void ValidacionesDoctorConsultorioHorario()
        {
            ValidarConsultorio();
            ValidarHorario();
            ValidarEstado();
        }

        public class SlotHorarioDisponible
        {
            public string DoctorNombres { get; set; } = string.Empty;
            public string DoctorPaterno { get; set; } = string.Empty;
            public int ConsultorioPiso { get; set; }
            public int ConsultorioNumero { get; set; }
            public string HoraInicioSlot { get; set; } = string.Empty; // NVARCHAR(5) en SQL
            public string HoraFinSlot { get; set; } = string.Empty;     // NVARCHAR(5) en SQL
            public int DoctorConsultorioHorarioID { get; set; }
        }

        private void ValidarConsultorio()
        {
            const string consultorio = "Consultorio";
            ValidadorPropiedad.ObjetoNulo(Consultorio, consultorio);
            if (Consultorio.ConsultorioID <= 0)
                throw new ArgumentException($"El campo '{consultorio}' no puede estar vacío o en su valor por defecto.");
        }

        private void ValidarHorario()
        {
            const string horario = "Horario";
            ValidadorPropiedad.ObjetoNulo(Horario, horario);
            if (Horario.HorarioID <= 0)
                throw new ArgumentException($"El campo '{horario}' no puede estar vacío o en su valor por defecto.");
        }

        private void ValidarEstado()
        {
            const string estadoDoctorConsultorioHorario = "Estado del doctor en su consultorio y horario";
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoDoctorConsultorioHorario}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}
