using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface ICargoRepositorio
    {
        Task<bool> VerificarSiCargoExisteAsync(string descripcion);
        Task<IEnumerable<Cargo>> BuscarCargoAsync(int? cargoId = null, string? descripcion = null, EstadoGeneral? estado = null);
        Task<int> CrearCargoAsync(Cargo cargo);
        Task EditarCargoAsync(Cargo cargo);
        Task CambiarEstadoCargoAsync(int cargoId, EstadoGeneral nuevoEstado);
        Task<List<Cargo>> ListarCargosPorEstadoAsync(EstadoGeneral estado);
    }
}
