namespace Layer.Aplication.Exceptions
{
    public class ExcepcionTipoContrato : Exception
    {
        public const string ERROR_DE_CREACION_TIPO_CONTRATO = "No se pudo crear el tipo de CONTRATO.";
        public const string ERROR_DE_BUSQUEDA_TIPO_CONTRATO = "Tipo de CONTRATO no encontrado.";
        public const string ERROR_DE_VISUALIZACION_TIPO_CONTRATO = "No se encontro ningun tipo de CONTRATO.";
        public const string ERROR_DE_EDICION_TIPO_CONTRATO = "No se pudo editar el tipo de CONTRATO.";
        public const string ERROR_DE_ELIMINACION_TIPO_CONTRATO = "No se pudo eliminar el tipo de CONTRATO.";
        public const string ERROR_DE_DUPLICACION_DE_TIPO_CONTRATO = "El tipo de CONTRATO ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_TIPO_CONTRATO = "El contrato fue encontrado, pero no en el estado solicitado. Verifique el estado actual del contrato.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_TIPO_CONTRATO = "El ID del contrato es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_TIPO_CONTRATO = "El ID del contrato es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_TIPO_CONTRATO = "La descripción del contrato es válida, pero no coincide con el estado solicitado.";

        public ExcepcionTipoContrato(string message) : base(message) { }
        public ExcepcionTipoContrato(string message, Exception innerException) : base(message, innerException) { }
    }
}
