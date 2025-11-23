namespace Layer.Aplication.DataTransferObjects
{
    public class CargoDto
    {

    }

    public class CargoCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class CargoEditarDto
    {
        public int CargoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class CargoListarDto
    {
        public int CargoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
    public enum EstadoCargoDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
