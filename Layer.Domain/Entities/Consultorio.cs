using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Consultorio
    {
        public int ConsultorioID { get; set; }
        public int Piso { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public EstadoGeneral Estado { get; set; }

        public void ValidacionesConsultorio()
        {
            ValidarPiso();
            ValidarNumero();
            ValidarCapacidad();
            ValidarDescripcion();
            ValidarEstado();
        }

        private void ValidarPiso()
        {
            const string pisoConsultorio = "Piso del consultorio";
            if (Piso <= 0)
                throw new ArgumentException($"El campo '{pisoConsultorio}' debe ser mayor a 0.");
            if (Piso > 3) // Ajustar según sea necesario
                throw new ArgumentException($"El campo '{pisoConsultorio}' no puede superar 3"); // Ajustar según sea necesario
        }

        private void ValidarNumero()
        {
            const string numeroConsultorio = "Número del consultorio";
            if (Numero <= 0)
                throw new ArgumentException($"El campo '{numeroConsultorio}' debe ser mayor a 0.");
            if (Numero > 20) // Ajustar según sea necesario
                throw new ArgumentException($"El campo '{numeroConsultorio}' no puede superar 20"); // Ajustar según sea necesario
        }

        private void ValidarCapacidad()
        {
            const string capacidadConsultorio = "Capacidad del consultorio";
            if (Capacidad <= 0)
                throw new ArgumentException($"El campo '{capacidadConsultorio}' debe ser mayor a 0.");
            if (Capacidad > 5) // Ajustar según sea necesario
                throw new ArgumentException($"El campo '{capacidadConsultorio}' no puede superar 5"); // Ajustar según sea necesario
        }

        private void ValidarDescripcion()
        {
            const string descripcionConsultorio = "Descripción del consultorio";
            const string mensajeInfraccion = "Solo puedes usar letras y espacios (máximo 150 caracteres)";
            ValidadorPropiedad.TextoNoVacio(Descripcion, descripcionConsultorio);
            ValidadorPropiedad.LongitudMaxima(Descripcion, 150, descripcionConsultorio);
            ValidadorPropiedad.Formato(Descripcion, PatronExpresion.LETRAS_ESPACIO, mensajeInfraccion, descripcionConsultorio);
        }

        private void ValidarEstado()
        {
            const string estadoConsultorio = "Estado del consultorio";
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoConsultorio}: El estado '{Estado}' no es un estado general válido.");
            }
        }

    }
}
