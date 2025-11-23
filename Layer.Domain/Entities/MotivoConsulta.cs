using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class MotivoConsulta
    {
        public int MotivoConsultaID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }
        public void ValidacionesMotivoConsulta()
        {
            ValidarDescripcion();
            ValidarEstado();
        }

        //Falta validar que el motivo de consulta no se repitan en la capa de servicio

        private void ValidarDescripcion()
        {
            const string descripcionMotivoConsulta = "Descripción del motivo de consulta";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 150 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Descripcion, descripcionMotivoConsulta);
            ValidadorPropiedad.LongitudMaxima(Descripcion, 150, descripcionMotivoConsulta);
            ValidadorPropiedad.Formato(Descripcion, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, descripcionMotivoConsulta);
        }

        private void ValidarEstado()
        {
            const string estadoMotivoConsulta = "Estado del motivo de consulta";
            // La validación ahora asegura que el valor de 'Estado' sea un miembro válido de EstadoGeneral
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoMotivoConsulta}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}
