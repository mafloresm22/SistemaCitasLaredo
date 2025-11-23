namespace Layer.Domain.Entities
{
    public class Grupo
    {
        public int GrupoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
