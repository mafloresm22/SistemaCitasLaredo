namespace Layer.Aplication.DataTransferObjects
{
    public class TipoConsultaDto
    {
    }

    public class TipoConsultaCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }
    public class TipoConsultaEditarDto
    {
        public int TipoConsultaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
    public class TipoConsultaBuscarDto
    {
        public int TipoConsultaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }

    }

    public class TipoConsultaListarDto
    {
        public int TipoConsultaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public enum EstadoTipoConsultaDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
