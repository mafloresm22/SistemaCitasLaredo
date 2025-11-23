using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layer.Aplication.Exceptions
{
    public class ExcepcionCalendario : Exception
    {

        public const string ERROR_DE_VISUALIZACION_CALENDARIO = "No se encontraron meses para el año y mes especificados.";
        public const string ERROR_DE_VISUALIZACION = "No se pudo visualizar el calendario.";

        public ExcepcionCalendario(string message) : base(message) { }
        public ExcepcionCalendario(string message, Exception innerException) : base(message, innerException) { }

    }
}
