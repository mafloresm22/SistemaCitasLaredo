using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layer.Aplication.Exceptions
{
    public class ExcepcionTipoFamiliar : Exception
    {

        public const string ERROR_DE_DUPLICACION = "Ya existe un tipo familiar con la descripción proporcionada.";
        public const string ERROR_DE_CREACION = "Ocurrió un error al crear el tipo familiar.";
        public const string ERROR_DE_BUSQUEDA = "No se encontró el tipo familiar con los filtros proporcionados.";
        public const string ERROR_DE_EDICION = "Ocurrió un error al editar el tipo familiar.";
        public const string ERROR_DE_ELIMINACION = "Ocurrió un error al cambiar el estado del tipo familiar.";
        public const string ERROR_DE_VISUALIZACION = "No se pudieron visualizar los registros de tipo familiar.";

        public ExcepcionTipoFamiliar(string message) : base(message) { }
        public ExcepcionTipoFamiliar(string message, Exception innerException) : base(message, innerException) { }
    }
}
