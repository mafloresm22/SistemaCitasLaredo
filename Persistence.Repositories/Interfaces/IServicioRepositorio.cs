using Layer.Domain.Entities;
using Layer.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories.Interfaces
{
    public interface IServicioRepositorio
    {
        Task<int> CrearServicioAsync(Servicio servicio);
        Task<bool> VerificarServicioExistenteAsync(string descripcion);
        Task<IEnumerable<Servicio>> BuscarServiciosAsync(Servicio? servicio = null);
        Task EditarServicioAsync(Servicio servicio);
        Task CambiarEstadoServicioAsync(int servicioID, EstadoGeneral estado);

    }
}
