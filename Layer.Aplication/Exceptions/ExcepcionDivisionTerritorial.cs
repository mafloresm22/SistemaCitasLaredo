namespace Layer.Aplication.Exceptions
{
    public class ExcepcionDivisionTerritorial : Exception
    {
        public const string ERROR_DE_CREACION = "Ocurrió un error al intentar crear la división territorial.";
        public const string ERROR_DE_EDICION = "Ocurrió un error al intentar editar la división territorial.";
        public const string ERROR_DE_BUSQUEDA = "No se encontraron divisiones territoriales que coincidan con los criterios de búsqueda.";
        public const string ERROR_DE_DUPLICACION = "La combinación de Nombre y Tipo para la División Territorial ya existe.";
        public const string ERROR_DE_ESTADO = "Ocurrió un error al cambiar el estado de la división territorial.";

        // Mensaje específico para el SP de unicidad (si se maneja desde el repositorio)
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_DIVISION = "El ID proporcionado existe, pero no coincide con los criterios de búsqueda de la División Territorial.";

        public ExcepcionDivisionTerritorial(string message) : base(message) { }
        public ExcepcionDivisionTerritorial(string message, Exception innerException) : base(message, innerException) { }
    }
}
