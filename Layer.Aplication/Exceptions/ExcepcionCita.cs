namespace Layer.Aplication.Exceptions
{
    public class ExcepcionCita : Exception
    {
        public const string ERROR_DE_CREACION_CITA = "No se pudo crear la cita.";
        public const string ERROR_DE_BUSQUEDA_CITA = "Cita no encontrada.";
        public const string ERROR_DE_VISUALIZACION_CITA = "No se encontro ninguna cita.";
        public const string ERROR_DE_EDICION_CITA = "No se pudo editar la cita.";
        public const string ERROR_DE_ELIMINACION_CITA = "No se pudo eliminar la cita.";
        public const string ERROR_DE_DUPLICACION_DE_CITA = "La cita ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_CITA = "El cita fue encontrado, pero no en el estado solicitado. Verifique el estado actual del cita.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CITA = "El ID del cita es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_CITA = "El ID del cita es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_CITA = "La descripción del cita es válida, pero no coincide con el estado solicitado.";
        public const string ERROR_FUERA_DE_HORARIO = "La cita esta en un rango fuera del horario del doctor";
        public ExcepcionCita(string message) : base(message) { }
        public ExcepcionCita(string message, Exception innerException) : base(message, innerException) { }
    }
}
