namespace Layer.Aplication.DataTransferObjects
{
    public class TipoDocumentoDto
    {
    }

    public class TipoDocumentoCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class TipoDocumentoEditarDto
    {
        public int TipoDocumentoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class TipoDocumentoListarDto
    {
        public int TipoDocumentoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public enum EstadoTipoDocumentoDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
