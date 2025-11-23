namespace Layer.Aplication.DataTransferObjects
{
    public class EspecialidadDto
    {
    }

    public class EspecialidadCrearDto
    {
        public int ServicioId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal MontoEspecialidad { get; set; }
        public int LimiteCitasDiarias { get; set; }
        public int Estado { get; set; }
    }

    public class EspecialidadEditarDto
    {
        public int EspecialidadId { get; set; }
        public int ServicioId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal MontoEspecialidad { get; set; }
        public int LimiteCitasDiarias { get; set; }
    }

    public class EspecialidadListarDto
    {
        public int EspecialidadId { get; set; }
        public string Servicio { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal MontoEspecialidad { get; set; }
        public int LimiteCitasDiarias { get; set; }
    }
    public class EspecialidadListarPorNombreDto
    {
        public int EspecialidadId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public enum EstadoEspecialidadDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
