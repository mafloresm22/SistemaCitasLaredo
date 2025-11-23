namespace Layer.Aplication.Exceptions
{
    public class ExcepcionMotivoConsulta : Exception
    {
        public const string ERROR_DE_CREACION_MOTIVO_CONSULTA = "No se pudo crear el motivo de consulta.";
        public const string ERROR_DE_BUSQUEDA_MOTIVO_CONSULTA = "Motivo de consulta no encontrado.";
        public const string ERROR_DE_VISUALIZACION_MOTIVO_CONSULTA = "No se encontro ningun motivo de consulta.";
        public const string ERROR_DE_EDICION_MOTIVO_CONSULTA = "No se pudo editar el motivo de consulta.";
        public const string ERROR_DE_ELIMINACION_MOTIVO_CONSULTA = "No se pudo eliminar el motivo de consulta.";
        public const string ERROR_DE_DUPLICACION_DE_MOTIVO_CONSULTA = "El motivo de consulta ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_MOTIVO_CONSULTA = "El motivo consulta fue encontrado, pero no en el estado solicitado. Verifique el estado actual del motivo consulta.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_MOTIVO_CONSULTA = "El ID del motivo consulta es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_MOTIVO_CONSULTA = "El ID del motivo consulta es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_MOTIVO_CONSULTA = "La descripción del motivo consulta es válida, pero no coincide con el estado solicitado.";

        public ExcepcionMotivoConsulta(string message) : base(message) { }
        public ExcepcionMotivoConsulta(string message, Exception innerException) : base(message, innerException) { }
    }
}
