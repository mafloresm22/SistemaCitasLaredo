namespace Layer.Domain.Entities
{
    public class Calendario
    {
        public DateTime Fecha { get; set; }
        public int Dia { get; set; }
        public int Mes { get; set; }
        public int Anio { get; set; }
        public Periodo Periodo { get; set; } = new Periodo();

    }
}
