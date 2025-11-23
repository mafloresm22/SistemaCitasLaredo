namespace Layer.Aplication.Exceptions
{
    public class ExcepcionTipoConsulta : Exception
    {
        public const string ERROR_DE_CREACION_TIPO_CONSULTA = "No se pudo crear el tipo de consulta.";
        public const string ERROR_DE_BUSQUEDA_TIPO_CONSULTA = "Tipo de consulta no encontrado.";
        public const string ERROR_DE_VISUALIZACION_TIPO_CONSULTA = "No se encontro ningun tipo de consulta.";
        public const string ERROR_DE_EDICION_TIPO_CONSULTA = "No se pudo editar el tipo de consulta.";
        public const string ERROR_DE_ELIMINACION_TIPO_CONSULTA = "No se pudo eliminar el tipo de consulta.";
        public const string ERROR_DE_DUPLICACION_DE_TIPO_CONSULTA = "El tipo de consulta ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_TIPO_CONSULTA = "El consulta fue encontrado, pero no en el estado solicitado. Verifique el estado actual del consulta.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_TIPO_CONSULTA = "El ID del consulta es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_TIPO_CONSULTA = "El ID del consulta es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_TIPO_CONSULTA = "La descripción del consulta es válida, pero no coincide con el estado solicitado.";

        public ExcepcionTipoConsulta(string message) : base(message) { }
        public ExcepcionTipoConsulta(string message, Exception innerException) : base(message, innerException) { }
    }
}
