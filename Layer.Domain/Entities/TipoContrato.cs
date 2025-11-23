using Layer.Domain.Enums;

namespace Layer.Domain.Entities
{
    public class TipoContrato
    {
        public int TipoContratoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }
    }
}
