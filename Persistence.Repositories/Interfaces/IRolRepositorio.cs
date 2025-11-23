using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IRolRepositorio
    {
        Task<bool> VerificarSiRolExistePorDescripcionAsync(string nombreRol);
        Task<IEnumerable<Rol>> BuscarRolAsync(int? rolId = null, string? descripcion = null, EstadoGeneral? estado = null);
        Task<int> CrearRolAsync(Rol rol);
        Task EditarRolAsync(Rol rol);
        Task CambiarEstadoRolAsync(int rolId, EstadoGeneral nuevoEstado);
        Task<List<Rol>> ListarRolesPorEstadoAsync(EstadoGeneral estado);

    }
}
