namespace Layer.Aplication.Exceptions
{
    public class ExcepcionDoctor : Exception
    {
        public const string ERROR_DE_CREACION = "No se pudo crear el doctor.";
        public const string ERROR_DE_BUSQUEDA = "Doctor no encontrado.";
        public const string ERROR_DE_VISUALIZACION = "No se encontro ningun doctor.";
        public const string ERROR_DE_EDICION = "No se pudo editar el doctor.";
        public const string ERROR_DE_ELIMINACION = "No se pudo eliminar el doctor.";
        public const string ERROR_DE_DUPLICACION_DE_DOCTOR = "El doctor ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_DOCTOR = "El doctor fue encontrado, pero no en el estado solicitado. Verifique el estado actual del doctor.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_DOCTOR = "El ID del doctor es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_DOCTOR = "El ID del doctor es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_DOCTOR = "La descripción del doctor es válida, pero no coincide con el estado solicitado.";
        public ExcepcionDoctor(string message) : base(message) { }
        public ExcepcionDoctor(string message, Exception innerException) : base(message, innerException) { }
    }
}
