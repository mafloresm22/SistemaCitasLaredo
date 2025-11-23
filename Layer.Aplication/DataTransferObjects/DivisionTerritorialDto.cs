using Layer.Domain.Enums;

namespace Layer.Aplication.DataTransferObjects
{
    internal class DivisionTerritorialDto
    {
    }

    public class DivisionTerritorialBuscarDto
    {
        public int DivisionTerritorialId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Distrito { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class DivisionTerritorialCrearDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Ej: Sector, Urbanización, etc.
        public string Distrito { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }
    }
    public class DivisionTerritorialEditarDto
    {
        public int DivisionTerritorialId { get; set; } // Solo para edición
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Ej: Sector, Urbanización, etc.
        public string Distrito { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }
    }
}
