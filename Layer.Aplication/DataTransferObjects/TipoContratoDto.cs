using Layer.Domain.Enums;

namespace Layer.Aplication.DataTransferObjects
{
    public class TipoContratoDto
    {
    }
    public class TipoContratoBuscarDto
    {
        public int TipoContratoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class TipoContratoCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; } // Usado en ambos
    }

    public class TipoContratoEditarDto
    {
        public int TipoContratoId { get; set; } // Usado en edición
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; } // Usado en ambos
    }
}
