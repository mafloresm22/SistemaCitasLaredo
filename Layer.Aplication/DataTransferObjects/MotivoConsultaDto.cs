namespace Layer.Aplication.DataTransferObjects
{
    public class MotivoConsultaDto
    {
    }

    public class MotivoConsultaCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class MotivoConsultaEditarDto
    {
        public int MotivoConsultaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class MotivoConsultaBuscarDto
    {
        public int MotivoConsultaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }

    }

    public class MotivoConsultaListarDto
    {
        public int MotivoConsultaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }




    public enum EstadoMotivoConsultaDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
