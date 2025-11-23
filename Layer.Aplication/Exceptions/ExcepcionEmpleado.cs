namespace Layer.Aplication.Exceptions
{
    public class ExcepcionEmpleado : Exception
    {
        public const string ERROR_DE_CREACION_EMPLEADO = "No se pudo crear el empleado.";
        public const string ERROR_DE_BUSQUEDA_EMPLEADO = "Empleado no encontrado.";
        public const string ERROR_DE_VISUALIZACION_EMPLEADO = "No se encontro ningun empleado.";
        public const string ERROR_DE_EDICION_EMPLEADO = "No se pudo editar el empleado.";
        public const string ERROR_DE_ELIMINACION_EMPLEADO = "No se pudo eliminar el empleado.";
        public const string ERROR_DE_DUPLICACION_DE_EMPLEADO = "El cargo ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_EMPLEADO = "El cargo fue encontrado, pero no en el estado solicitado. Verifique el estado actual del cargo.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_EMPLEADO = "El ID del cargo es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_EMPLEADO = "El ID del cargo es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_EMPLEADO = "La descripción del cargo es válida, pero no coincide con el estado solicitado.";
        public ExcepcionEmpleado(string message) : base(message) { }
        public ExcepcionEmpleado(string message, Exception innerException) : base(message, innerException) { }
    }
}
