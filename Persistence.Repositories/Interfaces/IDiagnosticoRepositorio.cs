using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IDiagnosticoRepositorio
    {
        Task<IEnumerable<Diagnostico>> BuscarDiagnosticoAsync(int? diagnosticoId = null, int? citaId = null, int? pacienteId = null, DateTime? fechaRegistro = null, EstadoGeneral? estado = null);
        Task<int> CrearDiagnosticoAsync(Diagnostico diagnostico);
        Task EditarDiagnosticoAsync(Diagnostico diagnostico);
        Task CambiarEstadoDiagnosticoAsync(int diagnosticoId, EstadoGeneral nuevoEstado);
        Task<List<Diagnostico>> ListarDiagnosticosPorEstadoAsync(EstadoGeneral estado);
    }
}
