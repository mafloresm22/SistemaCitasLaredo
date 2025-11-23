using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Rol
    {
        public int RolID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }

        public void ValidacionesRol()
        {
            ValidarDescripcion();
            ValidarEstado();
        }

        //Falta validar que las descripciones no se repitan en la capa de servicio
        private void ValidarDescripcion()
        {
            const string descripcionRol = "Descripción del rol";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 150 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Descripcion, descripcionRol);
            ValidadorPropiedad.LongitudMaxima(Descripcion, 150, descripcionRol);
            ValidadorPropiedad.Formato(Descripcion, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, descripcionRol);
        }

        private void ValidarEstado()
        {
            const string estadoRol = "Estado del rol";
            // La validación ahora asegura que el valor de 'Estado' sea un miembro válido de EstadoGeneral
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoRol}: El estado '{Estado}' no es un estado general válido.");
            }
        }

    }
}
