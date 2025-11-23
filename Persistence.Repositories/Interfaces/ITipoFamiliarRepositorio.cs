using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface ITipoFamiliarRepositorio
    {
        Task<bool> VerificarExistenciaTipoFamiliarAsync(string descripcion);
        Task<IEnumerable<TipoFamiliar>> BuscarAsync(int? tipoFamiliarId = null, string? descripcion = null, int? estado = null);
        Task<int> CrearAsync(TipoFamiliar tipoFamiliar);
        Task<bool> EditarAsync(TipoFamiliar tipoFamiliar);
        Task<bool> CambiarEstadoTipoFamiliarAsync(int tipoFamiliarId, EstadoGeneral estado);
    }
}
