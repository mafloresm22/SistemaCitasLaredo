using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Periodo
    {
        public int PeriodoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoGeneral Estado { get; set; }

        public void ValidacionesPeriodo()
        {
            ValidarDescripcion();
            ValidarFechas();
            ValidarEstado();
        }

        //Falta validar que las descripciones no se repitan en la capa de servicio
        private void ValidarDescripcion()
        {
            const string descripcionPeriodo = "Descripción del periodo";
            const string mensajeInfraccion = "Solo puedes usar letras (máximo 6 caracteres) ejm: 202501";
            ValidadorPropiedad.TextoNoVacio(Descripcion, descripcionPeriodo);
            ValidadorPropiedad.LongitudMaxima(Descripcion, 6, descripcionPeriodo);
            ValidadorPropiedad.Formato(Descripcion, PatronExpresion.NUMERICO, mensajeInfraccion, descripcionPeriodo);
        }

        private void ValidarFechas()
        {
            const string fechaInicioPeriodo = "Fecha de inicio del periodo";
            const string fechaFinPeriodo = "Fecha de fin del periodo";
            if (FechaInicio == default)
                throw new ArgumentException($"El campo '{fechaInicioPeriodo}' no puede estar vacío o en su valor por defecto.");
            if (FechaFin == default)
                throw new ArgumentException($"El campo '{fechaFinPeriodo}' no puede estar vacío o en su valor por defecto.");
            if (FechaFin <= FechaInicio)
                throw new ArgumentException($"El campo '{fechaFinPeriodo}' debe ser posterior a la '{fechaInicioPeriodo}'.");
        }

        private void ValidarEstado()
        {
            const string estadoPeriodo = "Estado del periodo";
            // La validación ahora asegura que el valor de 'Estado' sea un miembro válido de EstadoGeneral
            if (!Enum.IsDefined(typeof(EstadoGeneral), Estado))
            {
                throw new ArgumentException($"{estadoPeriodo}: El estado '{Estado}' no es un estado general válido.");
            }
        }
    }
}
