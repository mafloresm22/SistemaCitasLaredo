namespace Layer.Domain.Entities
{
    public class DetalleCita
    {
        public Paciente Paciente { get; set; } = new Paciente();
        public Cita Cita { get; set; } = new Cita();
    }
}
