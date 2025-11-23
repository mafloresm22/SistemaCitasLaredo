namespace Layer.Aplication.Exceptions
{
    public class ExcepcionPeriodo : Exception
    {
        public const string ERROR_DE_CREACION = "No se pudo crear el periodo.";
        public const string ERROR_DE_BUSQUEDA = "Periodo no encontrado.";
        public const string ERROR_DE_VISUALIZACION = "No se encontro ningun periodo.";
        public const string ERROR_DE_EDICION = "No se pudo editar el periodo.";
        public const string ERROR_DE_ELIMINACION = "No se pudo eliminar el periodo.";
        public const string ERROR_DE_DUPLICACION_DE_PERIODO = "El periodo ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_PERIODO = "El periodo fue encontrado, pero no en el estado solicitado. Verifique el estado actual del periodo.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_PERIODO = "El ID del periodo es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_PERIODO = "El ID del periodo es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_PERIODO = "La descripción del periodo es válida, pero no coincide con el estado solicitado.";
        public ExcepcionPeriodo(string message) : base(message) { }
        public ExcepcionPeriodo(string message, Exception innerException) : base(message, innerException) { }
    }
}
