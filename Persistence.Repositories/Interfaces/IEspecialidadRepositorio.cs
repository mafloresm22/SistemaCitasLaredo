using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IEspecialidadRepositorio
    {
        Task<bool> VerificarSiEspecialidadExistePorDescripcionAsync(string descripcionEspecialidad);
        Task<IEnumerable<Especialidad>> BuscarEspecialidadAsync(int? especialidadId = null, int? servicioId = null, string? descripcion = null, EstadoGeneral? estado = null);
        Task<int> CrearEspecialidadAsync(Especialidad especialidad);
        Task EditarEspecialidadAsync(Especialidad especialidad);
        Task CambiarEstadoEspecialidadAsync(int especialidadId, EstadoGeneral nuevoEstado);
        Task<List<Especialidad>> ListarEspecialidadesPorEstadoAsync(EstadoGeneral estado);
        Task<List<Especialidad>> ListarEspecialidadesPorNombreAsync();
    }
}
