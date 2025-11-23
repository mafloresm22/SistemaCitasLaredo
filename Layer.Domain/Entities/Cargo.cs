using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Cargo
    {
        public int CargoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }

        public void ValidarCargo()
        {
            ValidarDescripcion();
            ValidarEstado();
        }

        private void ValidarDescripcion()
        {
            const string descripcionCargo = "Nombre del cargo";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 50 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Descripcion, descripcionCargo);
            ValidadorPropiedad.LongitudMaxima(Descripcion, 50, descripcionCargo);
            ValidadorPropiedad.Formato(Descripcion, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, descripcionCargo);
        }

        private void ValidarEstado()
        {
            const string estadoCargo = "Estado del cargo";
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoCargo}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}
