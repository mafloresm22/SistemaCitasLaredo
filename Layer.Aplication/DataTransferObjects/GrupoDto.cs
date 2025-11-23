namespace Layer.Aplication.DataTransferObjects
{
    internal class GrupoDto
    {
    }
    public class GrupoBuscarDto
    {
        public int GrupoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }

    public class GrupoCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
    }

    public class GrupoEditarDto
    {
        public int GrupoId { get; set; } // Solo para edición
        public string Descripcion { get; set; } = string.Empty;
    }

}
