namespace Layer.Aplication.Exceptions
{
    public class ExcepcionTipoDocumento : Exception
    {
        public const string ERROR_DE_CREACION = "No se pudo crear el tipo de documento.";
        public const string ERROR_DE_BUSQUEDA = "Tipo de documento no encontrado.";
        public const string ERROR_DE_VISUALIZACION = "No se encontro ningun tipo de documento.";
        public const string ERROR_DE_EDICION = "No se pudo editar el tipo de documento.";
        public const string ERROR_DE_ELIMINACION = "No se pudo eliminar el tipo de documento.";
        public const string ERROR_DE_DUPLICACION_DE_TIPO_DOCUMENTO = "El tipo de documento ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_TIPO_DOCUMENTO = "El tipo de documento fue encontrado, pero no en el estado solicitado. Verifique el estado actual del tipo de documento.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_TIPO_DOCUMENTO = "El ID del tipo de documento es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_TIPO_DOCUMENTO = "El ID del tipo de documento es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_TIPO_DOCUMENTO = "La descripción del tipo de documento es válida, pero no coincide con el estado solicitado.";

        public ExcepcionTipoDocumento(string message) : base(message) { }
        public ExcepcionTipoDocumento(string message, Exception innerException) : base(message, innerException) { }
    }
}
