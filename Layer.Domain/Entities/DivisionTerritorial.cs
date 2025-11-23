using Layer.Domain.Enums;

namespace Layer.Domain.Entities
{
    public class DivisionTerritorial
    {
        public int DivisionTerritorialID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Distrito { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }
    }
}
