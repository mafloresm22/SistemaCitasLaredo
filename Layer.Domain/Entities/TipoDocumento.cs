using Layer.Domain.Enums;
using Layer.Domain.Validation;


namespace Layer.Domain.Entities
{
    public class TipoDocumento
    {
        public int TipoDocumentoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }

        public void ValidacionesTipoDocumento()
        {
            ValidarDescripcion();
            ValidarEstado();
        }

        //Falta validar que las descripciones no se repitan en la capa de servicio

        private void ValidarDescripcion()
        {
            const string descripcionTipoDocumento = "Descripción del Tipo de Documento";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 150 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Descripcion, descripcionTipoDocumento);
            ValidadorPropiedad.LongitudMaxima(Descripcion, 150, descripcionTipoDocumento);
            ValidadorPropiedad.Formato(Descripcion, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, descripcionTipoDocumento);
        }

        private void ValidarEstado()
        {
            const string estadoTipoDocumento = "Estado del tipo documento";
            // La validación ahora asegura que el valor de 'Estado' sea un miembro válido de EstadoGeneral
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoTipoDocumento}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}
