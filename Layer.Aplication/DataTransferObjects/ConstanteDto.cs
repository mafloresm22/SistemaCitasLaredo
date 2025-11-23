namespace Layer.Aplication.DataTransferObjects
{
    internal class ConstanteDto
    {
    }

    public class ConstanteBuscarDto
    {
        public int ConstanteId { get; set; }
        public int GrupoId { get; set; }
        public int Valor { get; set; } // INT en DB y Entidad
        public string Descripcion { get; set; } = string.Empty;
        public string GrupoDescripcion { get; set; } = string.Empty; // Si el SP hace JOIN con Grupo
        public DateTime FechaRegistro { get; set; }
    }

    public class ConstanteCrearDto
    {
        public int GrupoId { get; set; }
        public int Valor { get; set; } // INT
        public string Descripcion { get; set; } = string.Empty;
    }
    public class ConstanteEditarDto
    {
        public int ConstanteId { get; set; } // Solo para edición
        public int GrupoId { get; set; }
        public int Valor { get; set; } // INT
        public string Descripcion { get; set; } = string.Empty;
    }
}
