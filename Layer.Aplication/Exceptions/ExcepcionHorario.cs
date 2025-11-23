namespace Layer.Aplication.Exceptions
{
    public class ExcepcionHorario : Exception
    {
        public const string ERROR_DE_CREACION_HORARIO = "No se pudo crear el horario.";
        public const string ERROR_DE_EDICION_HORARIO = "No se pudo editar el horario.";
        public const string ERROR_DE_ELIMINACION_HORARIO = "No se pudo eliminar el horario.";
        public const string ERROR_DE_DUPLICACION_DE_HORARIO = "El horario solicitado ya existe o se solapa con otro horario asignado al doctor para ese día y turno.";
        public const string ERROR_DE_BUSQUEDA_HORARIO = "Horario no encontrado.";
        public const string ERROR_DE_VISUALIZACION_HORARIO = "No se encontró ningún horario.";
        public const string ERROR_DE_ID_Y_CALENDARIO_ASOCIADO_HORARIO = "El ID del horario es válido, pero no coincide con el Calendario ID solicitado.";
        public const string ERROR_DE_ID_Y_TURNO_ASOCIADO_HORARIO = "El ID del horario es válido, pero no coincide con el Turno ID solicitado.";
        public const string ERROR_DE_ID_Y_DOCTOR_ASOCIADO_HORARIO = "El ID del horario es válido, pero no coincide con el Doctor proporcionado en el filtro.";
        public const string ERROR_DE_ID_Y_FECHA_ASOCIADO_HORARIO = "El ID del horario es válido, pero no coincide con la Fecha solicitada.";
        public ExcepcionHorario(string message) : base(message) { }
        public ExcepcionHorario(string message, Exception innerException) : base(message, innerException) { }
    }
}
