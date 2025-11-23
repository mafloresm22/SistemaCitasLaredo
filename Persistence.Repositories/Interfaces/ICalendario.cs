using Layer.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories.Interfaces
{
    public interface ICalendario
    {
        Task<IEnumerable<Calendario>> ListarMesesPorAnioAsync(int anio, int? mes = null);
        Task<IEnumerable<Calendario>> ListarCalendarioPorPeriodoAsync(int periodoId);
    }
}
