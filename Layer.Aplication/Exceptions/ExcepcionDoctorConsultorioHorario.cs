namespace Layer.Aplication.Exceptions
{
    public class ExcepcionDoctorConsultorioHorario : Exception
    {
        public const string ERROR_DE_CREACION_DE_DOCTOR_CONSULTORIO_HORARIO = "No se pudo crear la asignacion de horario al doctor en el consultorio.";
        public const string ERROR_DE_BUSQUEDA_DE_DOCTOR_CONSULTORIO_HORARIO = "Asignacion de horario al doctor en el consultorio no encontrada.";
        public const string ERROR_DE_VISUALIZACION_DE_DOCTOR_CONSULTORIO_HORARIO = "No se encontro ninguna asignacion de horario al doctor en el consultorio.";
        public const string ERROR_DE_EDICION_DE_DOCTOR_CONSULTORIO_HORARIO = "No se pudo editar la asignacion de horario al doctor en el consultorio.";
        public const string ERROR_DE_ELIMINACION_DE_DOCTOR_CONSULTORIO_HORARIO = "No se pudo eliminar la asignacion de horario al doctor en el consultorio.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_DE_DOCTOR_CONSULTORIO_HORARIO = "El ID del doctor consultorio horario es válido, pero no coincide con la descripción proporcionada";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_DE_DOCTOR_CONSULTORIO_HORARIO = "El ID del doctor consultorio horario es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DUPLICIDAD_ASIGNACION = "La asignación Doctor-Horario-Consultorio ya existe.";
        public const string ERROR_NO_ENCONTRADO = "Asignación no encontrada.";
        public const string ERROR_CREACION = "Error al crear la asignación.";
        public const string ERROR_SLOTS = "No se encontraron slots disponibles.";
        public ExcepcionDoctorConsultorioHorario(string message) : base(message) { }
        public ExcepcionDoctorConsultorioHorario(string message, Exception innerException) : base(message, innerException) { }
    }
}
