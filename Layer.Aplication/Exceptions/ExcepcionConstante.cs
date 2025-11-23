namespace Layer.Aplication.Exceptions
{
    public class ExcepcionConstante : Exception
    {
        public const string ERROR_DE_CREACION_CONSTANTE = "No se pudo crear el constante .";
        public const string ERROR_DE_BUSQUEDA_CONSTANTE = "Constante  no encontrado.";
        public const string ERROR_DE_VISUALIZACION_CONSTANTE = "No se encontro ningun constante .";
        public const string ERROR_DE_EDICION_CONSTANTE = "No se pudo editar el constante .";
        public const string ERROR_DE_ELIMINACION_CONSTANTE = "No se pudo eliminar el constante .";
        public const string ERROR_DE_DUPLICACION_DE_CONSTANTE = "El constante  ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_CONSTANTE = "El consulta fue encontrado, pero no en el estado solicitado. Verifique el estado actual del consulta.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CONSTANTE = "El ID del consulta es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_CONSTANTE = "El ID del consulta es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_CONSTANTE = "La descripción del consulta es válida, pero no coincide con el estado solicitado.";

        public ExcepcionConstante(string message) : base(message) { }
        public ExcepcionConstante(string message, Exception innerException) : base(message, innerException) { }
    }
}
