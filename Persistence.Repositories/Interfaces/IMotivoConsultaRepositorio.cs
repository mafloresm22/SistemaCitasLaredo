using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IMotivoConsultaRepositorio
    {
        Task<bool> VerificarSiMotivoConsultaExistePorDescripcionAsync(string nombreMotivoConsulta);
        Task<IEnumerable<MotivoConsulta>> BuscarMotivoConsultaAsync(int? motivoConsultaId = null, string? descripcion = null, EstadoGeneral? estado = null);
        Task<int> CrearMotivoConsultaAsync(MotivoConsulta motivoConsulta);
        Task EditarMotivoConsultaAsync(MotivoConsulta motivoConsulta);
        Task CambiarEstadoMotivoConsultaAsync(int motivoConsultaId, EstadoGeneral nuevoEstado);
        Task<List<MotivoConsulta>> ListarMotivoConsultasPorEstadoAsync(EstadoGeneral estado);
    }
}
