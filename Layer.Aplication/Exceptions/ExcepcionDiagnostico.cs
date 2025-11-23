namespace Layer.Aplication.Exceptions
{
    public class ExcepcionDiagnostico : Exception
    {
        public const string ERROR_DE_CREACION_DIAGNOSTICO = "No se pudo crear el diagnostico.";
        public const string ERROR_DE_BUSQUEDA_DIAGNOSTICO = "Diagnostico no encontrado.";
        public const string ERROR_DE_VISUALIZACION_DIAGNOSTICO = "No se encontro ningun diagnostico.";
        public const string ERROR_DE_EDICION_DIAGNOSTICO = "No se pudo editar el diagnostico.";
        public const string ERROR_DE_ELIMINACION_DIAGNOSTICO = "No se pudo eliminar el diagnostico.";
        public const string ERROR_DE_DUPLICACION_DE_DIAGNOSTICO = "El diagnostico ya existe.";
        // Mensajes de conflictos de filtros (ID)
        public const string ERROR_DE_ID_Y_CITA_ASOCIADO_DIAGNOSTICO = "El ID del diagnóstico es válido, pero no corresponde al ID de Cita proporcionado.";
        public const string ERROR_DE_ID_Y_PACIENTE_ASOCIADO_DIAGNOSTICO = "El ID del diagnóstico es válido, pero no corresponde al ID del Paciente proporcionado.";
        public const string ERROR_DE_ID_Y_FECHA_ASOCIADO_DIAGNOSTICO = "El ID del diagnóstico es válido, pero no coincide con la fecha de registro proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_DIAGNOSTICO = "El ID del diagnóstico es válido, pero no coincide con el estado solicitado.";

        // Mensajes de conflictos de filtros (Sin ID)
        public const string ERROR_DE_CITA_Y_ESTADO_ASOCIADO_DIAGNOSTICO = "El ID de Cita es válido, pero no se encontró un diagnóstico asociado con el estado solicitado.";
        public const string ERROR_DE_PACIENTE_Y_FECHA_ASOCIADO_DIAGNOSTICO = "El ID del Paciente es válido, pero no se encontró un diagnóstico con la fecha de registro proporcionada.";
        public const string ERROR_DE_PACIENTE_Y_ESTADO_ASOCIADO_DIAGNOSTICO = "El ID del Paciente es válido, pero no se encontró un diagnóstico asociado con el estado solicitado.";
        public ExcepcionDiagnostico(string message) : base(message) { }
        public ExcepcionDiagnostico(string message, Exception innerException) : base(message, innerException) { }
    }
}
