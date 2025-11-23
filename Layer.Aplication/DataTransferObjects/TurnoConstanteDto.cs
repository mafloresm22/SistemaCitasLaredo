namespace Layer.Aplication.DataTransferObjects
{
    public class TurnoConstanteDto
    {

    }
    public class TurnoConstanteBuscarDto
    {
        public int TurnoConstanteId { get; set; }
        public int GrupoId { get; set; }
        public string Valor { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Turno { get; set; } = string.Empty;
        public string GrupoDescripcion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }

    public class TurnoConstanteCrearDto
    {
        public int GrupoId { get; set; }
        public string Valor { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Turno { get; set; } = string.Empty;
    }

    public class TurnoConstanteEditarDto
    {
        public int TurnoConstanteId { get; set; } // Solo para edición
        public int GrupoId { get; set; }
        public string Valor { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Turno { get; set; } = string.Empty;
    }
}
