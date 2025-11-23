using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Horario
    {
        public int HorarioID { get; set; }
        public DateTime Fecha { get; set; }
        public Calendario Calendario { get; set; } = new Calendario();
        public Doctor Doctor { get; set; } = new Doctor();
        public TurnoConstante TurnoConstante { get; set; } = new TurnoConstante();
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        public void ValidacionesHorario()
        {
            ValidarHoras();
        }

        private void ValidarHoras()
        {
            const string horaInicioHorario = "Hora de inicio del horario";
            const string horaFinHorario = "Hora de fin del horario";
            ValidadorPropiedad.TextoNoVacio(HoraInicio.ToString(), horaInicioHorario);
            ValidadorPropiedad.TextoNoVacio(HoraFin.ToString(), horaFinHorario);
            if (HoraFin <= HoraInicio)
                throw new ArgumentException($"El campo '{horaFinHorario}' debe ser posterior a la '{horaInicioHorario}'.");
        }

        public class HorarioFiltroDto
        {
            public int HorarioId { get; set; }
            public string NombreCompletoDoctor { get; set; } = string.Empty;
            public string CargoTipoContrato { get; set; } = string.Empty; // Mapea TCO.Descripcion (Cargo)
            public string Especialidad { get; set; } = string.Empty;
            public DateTime Fecha { get; set; }
            public string Turno { get; set; } = string.Empty; // Mapea TC.Turno
        }
    }
}
