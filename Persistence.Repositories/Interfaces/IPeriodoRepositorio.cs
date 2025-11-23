using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IPeriodoRepositorio
    {
        Task<bool> VerificarSiPeriodoExistePorDescripcionAsync(string descripcionPeriodo);
        Task<IEnumerable<Periodo>> BuscarPeriodoAsync(int? periodoId = null, string? descripcion = null, EstadoGeneral? estado = null);
        Task CrearPeriodoAsync(int anio);
        Task CambiarEstadoPeriodoAsync(int periodoId, EstadoGeneral nuevoEstado);
        Task<List<Periodo>> ListarPeriodosPorEstadoAsync(EstadoGeneral estado);

    }
}
