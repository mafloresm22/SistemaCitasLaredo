using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Diagnostico
    {

        public int DiagnosticoID { get; set; }
        public int CitaID { get; set; }
        //pacienteID??
        public Paciente Paciente { get; set; } = new Paciente();
        public Cita Cita { get; set; } = new Cita();
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public EstadoGeneral Estado { get; set; }
        public DoctorConsultorioHorario DoctorConsultorioHorario { get; set; } = new DoctorConsultorioHorario();

        public void ValidacionesDiagnostico()
        {
            ValidarCita();
            ValidarFecha();
            //ValidarPaciente();
            ValidarEstado();
        }

        private void ValidarCita()
        {
            const string diagnosticoCitaID = "Diagnostico de la cita";
            ValidadorPropiedad.ObjetoNulo(Cita, diagnosticoCitaID);
            if (Cita.CitaID <= 0)
            {
                throw new ArgumentException($"El campo '{diagnosticoCitaID}' debe tener un ID válido");
            }
        }

        private void ValidarFecha()
        {
            const string fechaDiagnostico = "Fecha del diagnóstico";
            if (FechaRegistro == default)
                throw new ArgumentException($"El campo '{fechaDiagnostico}' no puede estar vacío o en su valor por defecto.");
            if (FechaRegistro > DateTime.Now)
                throw new ArgumentException($"El campo '{fechaDiagnostico}' no puede ser una fecha futura.");
        }

        //private void ValidarPaciente()
        //{
        //    const string diagnosticoPaciente = "Paciente del diagnóstico";
        //    ValidadorPropiedad.ObjetoNulo(Cita, diagnosticoPaciente);

        //    // Asumiendo que las comprobaciones de nulidad Cita.DetalleCita y Cita.DetalleCita.Paciente
        //    // se hicieron en la corrección anterior, nos enfocamos en el ID.

        //    // CORRECCIÓN: Lanza la excepción SÓLO si el ID NO es válido (0 o negativo)
        //    if (Cita.DetalleCita.Paciente.PacienteID <= 0)
        //    {
        //        throw new ArgumentException($"El campo '{diagnosticoPaciente}' debe tener un ID válido");
        //    }

        //    // Si PacienteID > 0, la validación pasa silenciosamente.
        //}

        private void ValidarEstado()
        {
            const string estadoDiagnostico = "Estado del diagnostico";
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoDiagnostico}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}
