using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layer.Aplication.DataTransferObjects
{
    internal class ServicioDto
    {
    }

    public class ServicioCrearDto
    {
        public int ServicioGrupoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; } // Debería mapearse al Enum en el servicio
    }

    // DTO para la edición de un Servicio (Entrada)
    public class ServicioEditarDto
    {
        public int ServicioGrupoID { get; set; }

        public int ServicioID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    // DTO para la búsqueda y listado (Salida/Filtro)
    public class ServicioBusquedaDTO
    {
        public int? ServicioID { get; set; }
        public int ServicioGrupoID { get; set; }
        public string? Descripcion { get; set; }
        public int? Estado { get; set; }
    }

    // DTO para el resultado del listado (Salida)
    public class ServicioDetalleDTO
    {
        public int ServicioID { get; set; }
        public string Grupo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty; // Mostrar como string (Activo, Inactivo)
    }
}
