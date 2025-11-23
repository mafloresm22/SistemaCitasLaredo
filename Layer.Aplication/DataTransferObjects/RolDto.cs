namespace Layer.Aplication.DataTransferObjects
{
    public class RolDto
    {
    }

    public class RolCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class RolEditarDto
    {
        public int RolId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class RolListarDto
    {
        public int RolId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
    public enum EstadoRolDto
    {
        Activado = 31,
        Inactivado = 32
    }
}
