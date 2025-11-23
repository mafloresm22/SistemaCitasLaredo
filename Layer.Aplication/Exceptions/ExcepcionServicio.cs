using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layer.Aplication.Exceptions
{
    public class ExcepcionServicio : Exception
    {
        public const string ERROR_CREACION = "No se pudo crear el servicio.";
        public const string ERROR_EDICION = "No se pudo editar el servicio.";
        public const string ERROR_DE_ELIMINACION = "No se pudo eliminar el servicio.";
        public const string ERROR_DESCRIPCION_DUPLICADA = "La descripción del servicio ya existe.";
        public const string ERROR_VISUALIZACION = "Error al buscar servicios.";
        public const string ERROR_ID_NO_ENCONTRADO = "El servicio ID no existe.";
        public const string ERROR_DE_ID_Y_DESCRIPCION_ASOCIADO_SERVICIO = "El ID existe, pero la descripción proporcionada no coincide.";
        public const string ERROR_DE_ID_Y_ESTADO_ASOCIADO_SERVICIO = "El ID existe, pero el estado proporcionado no coincide.";

        public ExcepcionServicio(string message) : base(message) { }
        public ExcepcionServicio(string message, Exception innerException) : base(message, innerException) { }
    }
}
