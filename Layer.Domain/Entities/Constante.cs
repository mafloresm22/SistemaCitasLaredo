namespace Layer.Domain.Entities
{
    public class Constante
    {
        public int ConstanteID { get; set; }
        public Grupo Grupo { get; set; } = new Grupo();
        public int Valor { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

    }
}
