namespace Layer.Domain.Entities
{
    public class TurnoConstante
    {
        public int TurnoConstanteID { get; set; }
        public Grupo Grupo { get; set; } = new Grupo();
        public string Valor { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Turno { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
