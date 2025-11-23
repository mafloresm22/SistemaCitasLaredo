namespace Layer.Aplication.Exceptions
{
    public class ExcepcionResponsablePaciente : Exception
    {
        public const string ERROR_DE_CREACION = "Ocurrió un error al intentar registrar la relación de responsabilidad.";
        public const string ERROR_DE_EDICION = "Ocurrió un error al intentar editar la relación de responsabilidad.";
        public const string ERROR_DE_BUSQUEDA = "No se encontraron relaciones de responsabilidad que coincidan con los criterios.";
        public const string ERROR_DE_ESTADO = "Ocurrió un error al cambiar el estado de la relación de responsabilidad.";
        public const string ERROR_DE_DUPLICACION = "La relación de responsabilidad entre este usuario y paciente ya existe.";
        public const string ERROR_ID_INVALIDO = "Los IDs de Usuario y/o Paciente proporcionados son inválidos.";
        public ExcepcionResponsablePaciente(string message) : base(message) { }
        public ExcepcionResponsablePaciente(string message, Exception innerException) : base(message, innerException) { }
    }
}
