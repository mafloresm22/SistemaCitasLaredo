namespace Layer.Aplication.Exceptions
{
    public class ExcepcionPaciente : Exception
    {
        public const string ERROR_DE_CREACION = "No se pudo crear el paciente.";
        public const string ERROR_DE_BUSQUEDA = "Paciente no encontrado.";
        public const string ERROR_DE_VISUALIZACION = "No se encontro ningun paciente.";
        public const string ERROR_DE_EDICION = "No se pudo editar el paciente.";
        public const string ERROR_DE_ELIMINACION = "No se pudo eliminar el paciente.";
        public const string ERROR_DE_DUPLICACION_DE_PACIENTE = "El paciente ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_PACIENTE = "El paciente fue encontrado, pero no en el estado solicitado. Verifique el estado actual del paciente.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_PACIENTE = "El ID del paciente es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_PACIENTE = "El ID del paciente es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_PACIENTE = "La descripción del paciente es válida, pero no coincide con el estado solicitado.";
        public ExcepcionPaciente(string message) : base(message) { }
        public ExcepcionPaciente(string message, Exception innerException) : base(message, innerException) { }
    }
}
