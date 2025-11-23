namespace Layer.Aplication.Exceptions
{
    public class ExcepcionCargo : Exception
    {
        public const string ERROR_DE_CREACION = "No se pudo crear el cargo.";
        public const string ERROR_DE_BUSQUEDA = "Cargo no encontrado.";
        public const string ERROR_DE_VISUALIZACION = "No se encontro ningun cargo.";
        public const string ERROR_DE_EDICION = "No se pudo editar el cargo.";
        public const string ERROR_DE_ELIMINACION = "No se pudo eliminar el cargo.";
        public const string ERROR_DE_DUPLICACION_DE_CARGO = "El cargo ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_CARGO = "El cargo fue encontrado, pero no en el estado solicitado. Verifique el estado actual del cargo.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_CARGO = "El ID del cargo es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_CARGO = "El ID del cargo es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_CARGO = "La descripción del cargo es válida, pero no coincide con el estado solicitado.";


        public ExcepcionCargo(string message) : base(message) { }
        public ExcepcionCargo(string message, Exception innerException) : base(message, innerException) { }
    }
}
