namespace Layer.Aplication.Exceptions
{
    public class ExcepcionConsultorio : Exception
    {
        public const string ERROR_DE_CREACION_CONSULTORIO = "No se pudo crear el consultorio.";
        public const string ERROR_DE_BUSQUEDA_CONSULTORIO = "Consultorio no encontrado.";
        public const string ERROR_DE_VISUALIZACION_CONSULTORIO = "No se encontro ningun consultorio.";
        public const string ERROR_DE_EDICION_CONSULTORIO = "No se pudo editar el consultorio.";
        public const string ERROR_DE_ELIMINACION_CONSULTORIO = "No se pudo eliminar el consultorio.";
        public const string ERROR_DE_DUPLICACION_DE_CONSULTORIO = "El consultorio ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_CONSULTORIO = "El consultorio fue encontrado, pero no en el estado solicitado. Verifique el estado actual del consultorio.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CONSULTORIO = "El ID del consultorio es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_CONSULTORIO = "El ID del consultorio es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_CONSULTORIO = "La descripción del consultorio es válida, pero no coincide con el estado solicitado.";
        public ExcepcionConsultorio(string message) : base(message) { }
        public ExcepcionConsultorio(string message, Exception innerException) : base(message, innerException) { }
    }
}
