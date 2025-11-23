namespace Layer.Aplication.Exceptions
{
    public class ExcepcionTurnoConstante : Exception
    {
        public const string ERROR_DE_CREACION_TURNO_CONSTANTE = "No se pudo crear el turno .";
        public const string ERROR_DE_BUSQUEDA_TURNO_CONSTANTE = "Turno  no encontrado.";
        public const string ERROR_DE_VISUALIZACION_TURNO_CONSTANTE = "No se encontro ningun turno .";
        public const string ERROR_DE_EDICION_TURNO_CONSTANTE = "No se pudo editar el turno .";
        public const string ERROR_DE_ELIMINACION_TURNO_CONSTANTE = "No se pudo eliminar el turno .";
        public const string ERROR_DE_DUPLICACION_DE_TURNO_CONSTANTE = "El turno  ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_TURNO_CONSTANTE = "El consulta fue encontrado, pero no en el estado solicitado. Verifique el estado actual del consulta.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_TURNO_CONSTANTE = "El ID del consulta es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_TURNO_CONSTANTE = "El ID del consulta es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_TURNO_CONSTANTE = "La descripción del consulta es válida, pero no coincide con el estado solicitado.";

        public ExcepcionTurnoConstante(string message) : base(message) { }
        public ExcepcionTurnoConstante(string message, Exception innerException) : base(message, innerException) { }
    }
}
