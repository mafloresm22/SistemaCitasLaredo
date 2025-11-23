using Layer.Domain.Enums;
using Layer.Domain.Validation;


namespace Layer.Domain.Entities
{
    public class TipoConsulta
    {
        public int TipoConsultaID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }
        public void ValidacionesTipoConsulta()
        {
            ValidarDescripcion();
            ValidarEstado();
        }

        //Falta validar que las descripciones no se repitan en la capa de servicio

        private void ValidarDescripcion()
        {
            const string descripcionTipoConsulta = "Descripción del tipo de consulta";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 150 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Descripcion, descripcionTipoConsulta);
            ValidadorPropiedad.LongitudMaxima(Descripcion, 150, descripcionTipoConsulta);
            ValidadorPropiedad.Formato(Descripcion, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, descripcionTipoConsulta);
        }

        private void ValidarEstado()
        {
            const string estadoTipoConsulta = "Estado del tipo de consulta";
            // La validación ahora asegura que el valor de 'Estado' sea un miembro válido de EstadoGeneral
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoTipoConsulta}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}
