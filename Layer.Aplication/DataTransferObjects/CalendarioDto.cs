using Layer.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layer.Aplication.DataTransferObjects
{
    public class CalendarioMesDTO
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
    }

    public class CalendarioPeriodo
    {
        public DateTime Fecha { get; set; }
        public int Dia { get; set; }
        public int Mes { get; set; }
        public int Anio { get; set; }
        public int Periodo { get; set; } 
    }
}
