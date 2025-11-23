using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IEmpleadoRepositorio
    {
        Task<bool> VerificarSiEmpleadoExistePorNumeroDocumentoAsync(string numeroDocumento);
        Task<IEnumerable<Empleado>> BuscarEmpleadoAsync(int? empleadoId = null, string? numeroDocumento = null, int? empleadoCargoId = null, EstadoEmpleado? estado = null);
        Task<int> CrearEmpleadoAsync(Empleado empleado);
        Task EditarEmpleadoAsync(Empleado empleado);
        Task CambiarEstadoEmpleadoAsync(int empleadoId, EstadoEmpleado nuevoEstado);
        Task<List<Empleado>> ListarEmpleadosPorEstadoAsync(EstadoEmpleado estado);
    }
}
