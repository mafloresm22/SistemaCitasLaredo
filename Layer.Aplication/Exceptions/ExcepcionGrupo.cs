namespace Layer.Aplication.Exceptions
{
    public class ExcepcionGrupo : Exception
    {
        public const string ERROR_DE_CREACION_GRUPO = "No se pudo crear el grupo.";
        public const string ERROR_DE_BUSQUEDA_GRUPO = "Grupo no encontrado.";
        public const string ERROR_DE_VISUALIZACION_GRUPO = "No se encontro ningun grupo.";
        public const string ERROR_DE_EDICION_GRUPO = "No se pudo editar el grupo.";
        public const string ERROR_DE_ELIMINACION_GRUPO = "No se pudo eliminar el grupo.";
        public const string ERROR_DE_DUPLICACION_DE_GRUPO = "El grupo ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_GRUPO = "El grupo fue encontrado, pero no en el estado solicitado. Verifique el estado actual del grupo.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_GRUPO = "El ID del grupo es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_GRUPO = "El ID del grupo es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_GRUPO = "La descripción del grupo es válida, pero no coincide con el estado solicitado.";


        public ExcepcionGrupo(string message) : base(message) { }
        public ExcepcionGrupo(string message, Exception innerException) : base(message, innerException) { }
    }
}
