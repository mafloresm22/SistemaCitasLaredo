using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IConsultorioRepositorio
    {
        Task<bool> VerificarSiConsultorioExistePorNumeroAsync(int numeroConsultorio);
        Task<IEnumerable<Consultorio>> BuscarConsultorioAsync(int? consultorioId = null, int? numero = null, string? descripcion = null, EstadoGeneral? estado = null);
        Task<int> CrearConsultorioAsync(Consultorio consultorio);
        Task EditarConsultorioAsync(Consultorio consultorio);
        Task CambiarEstadoConsultorioAsync(int consultorioId, EstadoGeneral nuevoEstado);
        Task<List<Consultorio>> ListarConsultoriosPorEstadoAsync(EstadoGeneral estado);
    }
}
