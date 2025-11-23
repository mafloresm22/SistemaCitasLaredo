namespace Layer.Aplication.DataTransferObjects
{
    public class ConsultorioDto
    {
    }

    public class ConsultorioCrearDto
    {
        public int Piso { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class ConsultorioEditarDto
    {
        public int ConsultorioId { get; set; }
        public int Piso { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class ConsultorioBuscarDto
    {
        public int ConsultorioId { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public int Piso { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public int Estado { get; set; }

    }


    public class ConsultorioListarDto
    {
        public int ConsultorioId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Numero { get; set; }
        public int Piso { get; set; }
        public int Capacidad { get; set; }
    }


    public enum EstadoConsultorioDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
