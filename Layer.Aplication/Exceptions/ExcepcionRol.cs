namespace Layer.Aplication.Exceptions
{
    public class ExcepcionRol : Exception
    {
        public const string ERROR_DE_CREACION = "No se pudo crear el rol.";
        public const string ERROR_DE_BUSQUEDA = "Rol no encontrado.";
        public const string ERROR_DE_VISUALIZACION = "No se encontro ningun rol.";
        public const string ERROR_DE_EDICION = "No se pudo editar el rol.";
        public const string ERROR_DE_ELIMINACION = "No se pudo eliminar el rol.";
        public const string ERROR_DE_DUPLICACION_DE_ROL = "El rol ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_ROL = "El rol fue encontrado, pero no en el estado solicitado. Verifique el estado actual del rol.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_ROL = "El ID del rol es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_ROL = "El ID del rol es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_ROL = "La descripción del rol es válida, pero no coincide con el estado solicitado.";
        public ExcepcionRol(string message) : base(message) { }
        public ExcepcionRol(string message, Exception innerException) : base(message, innerException) { }

    }
}
