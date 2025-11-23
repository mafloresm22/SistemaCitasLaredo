namespace Layer.Aplication.Exceptions
{
    public class ExcepcionUsuario : Exception
    {
        public const string ERROR_DE_CREACION_USUARIO = "No se pudo crear el usuario.";
        public const string ERROR_DE_BUSQUEDA_USUARIO = "Usuario no encontrado.";
        public const string ERROR_DE_VISUALIZACION_USUARIO = "No se encontro ningun usuario.";
        public const string ERROR_DE_EDICION_USUARIO = "No se pudo editar el usuario.";
        public const string ERROR_DE_ELIMINACION_USUARIO = "No se pudo eliminar el usuario.";
        public const string ERROR_DE_DUPLICACION_DE_USUARIO = "El usuario ya existe.";
        public const string ERROR_DE_ESTADO_ASOCIADO_USUARIO = "El usuario fue encontrado, pero no en el estado solicitado. Verifique el estado actual del usuario.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_USUARIO = "El ID del usuario es válido, pero no coincide con la descripción proporcionada.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_USUARIO = "El ID del usuario es válido, pero no coincide con el estado solicitado.";
        public const string ERROR_DE_DESCRIPCION_Y_ESTADO_ASOCIADO_USUARIO = "La descripción del usuario es válida, pero no coincide con el estado solicitado.";
        public const string ERROR_CREDENCIALES_INVALIDA = "Credenciales de usuario inválidas.";
        public const string ERROR_USUARIO_INACTIVO = "El usuario está inactivo.";

        public ExcepcionUsuario(string message) : base(message) { }
        public ExcepcionUsuario(string message, Exception innerException) : base(message, innerException) { }
    }
}
