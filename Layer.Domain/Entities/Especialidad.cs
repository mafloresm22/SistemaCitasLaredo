using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Especialidad
    {
        public int EspecialidadID { get; set; }
        public Servicio Servicio { get; set; } = new Servicio();
        public string Descripcion { get; set; } = string.Empty;
        public decimal MontoEspecialidad { get; set; }
        public int LimiteCitasDiarias { get; set; }
        public EstadoGeneral Estado { get; set; }

        public void ValidacionesEspecialidad()
        {
            ValidarDescripcion();
            ValidarMontoEspecialidad();
            ValidarLimiteCitasDiarias();
            ValidarEstado();
        }

        //Falta validar que el la descripcion de la especialidad no se repitan en la capa de servicio

        private void ValidarDescripcion()
        {
            const string descripcionEspecialidad = "Descripción de la especialidad";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 150 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Descripcion, descripcionEspecialidad);
            ValidadorPropiedad.LongitudMaxima(Descripcion, 150, descripcionEspecialidad);
            ValidadorPropiedad.Formato(Descripcion, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, descripcionEspecialidad);
        }

        private void ValidarMontoEspecialidad()
        {
            const string montoEspecialidad = "Monto de la especialidad";
            // Eliminamos la constante mensajeInfraccion ya que no se necesita la validación de formato.

            // VALIDACIÓN DE RANGO (Se mantiene, es CORRECTA)
            if (MontoEspecialidad <= 0)
                throw new ArgumentException($"El campo '{montoEspecialidad}' debe ser mayor a 0.");

            if (MontoEspecialidad > 10000) // Ajustar según sea necesario
                throw new ArgumentException($"El campo '{montoEspecialidad}' no puede superar 10,000.");

        }
        private void ValidarLimiteCitasDiarias()
        {
            const string limiteCitasDiarias = "Límite de citas diarias";
            if (LimiteCitasDiarias <= 0)
                throw new ArgumentException($"El campo '{limiteCitasDiarias}' debe ser mayor a 0.");
            if (LimiteCitasDiarias > 50) // Ajustar según sea necesario
                //deberia ser que por cada especialidad no puede superar cierto numero no general de 50 para todos OJO
                throw new ArgumentException($"El campo '{limiteCitasDiarias}' no puede superar 50."); // Ajustar según sea necesario
        }
        private void ValidarEstado()
        {
            const string estadoEspecialidad = "Estado de la especialidad";
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoEspecialidad}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}
