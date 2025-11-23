namespace Layer.Aplication.Exceptions
{
    public class ExcepcionEspecialidad : Exception
    {
        public const string ERROR_DE_CREACION = "No se pudo crear la especialidad.";
        public const string ERROR_DE_BUSQUEDA = "Especialidad no encontrada.";
        public const string ERROR_DE_VISUALIZACION = "No se encontro ninguna especialidad.";
        public const string ERROR_DE_EDICION = "No se pudo editar la especialidad.";
        public const string ERROR_DE_ELIMINACION = "No se pudo eliminar la especialidad.";
        public const string ERROR_DE_DUPLICACION_DE_ESPECIALIDAD = "La especialidad ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_ESPECIALIDAD = "El especialidad fue encontrado, pero no en el estado solicitado. Verifique el estado actual del especialidad.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_ESPECIALIDAD = "El ID del especialidad es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_ESPECIALIDAD = "El ID del especialidad es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_ESPECIALIDAD = "La descripción del especialidad es válida, pero no coincide con el estado solicitado.";
        public ExcepcionEspecialidad(string message) : base(message) { }
        public ExcepcionEspecialidad(string message, Exception innerException) : base(message, innerException) { }
    }
}
