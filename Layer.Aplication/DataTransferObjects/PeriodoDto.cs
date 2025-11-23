namespace Layer.Aplication.DataTransferObjects
{
    public class PeriodoDto
    {
    }

    public class PeriodoCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int Estado { get; set; }
    }

    public class PeriodoListarDto
    {
        public int PeriodoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }

    public enum EstadoPeriodoDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
