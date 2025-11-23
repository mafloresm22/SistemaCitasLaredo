using Layer.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layer.Aplication.DataTransferObjects
{
    public class TipoFamiliarDto
    {
        public int TipoFamiliarID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; } // Se puede mantener int o string según convenga
    }

    public class TipoFamiliarCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class TipoFamiliarEditarDto
    {
        public int TipoFamiliarID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Estado { get; set; }
    }

    public class TipoFamiliarCambiarEstadoDto
    {
        public int TipoFamiliarID { get; set; }
        public int Estado { get; set; }
    }
}
