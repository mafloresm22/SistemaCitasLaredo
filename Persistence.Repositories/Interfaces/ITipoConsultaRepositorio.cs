using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface ITipoConsultaRepositorio
    {
        Task<bool> VerificarSiTipoConsultaExistePorDescripcionAsync(string descripcion);
        Task<IEnumerable<TipoConsulta>> BuscarTipoConsultaAsync(int? tipoConsultaId = null, string? descripcion = null, EstadoGeneral? estado = null);
        Task<int> CrearTipoConsultaAsync(TipoConsulta tipoConsulta);
        Task EditarTipoConsultaAsync(TipoConsulta tipoConsulta);
        Task CambiarEstadoTipoConsultaAsync(int tipoConsultaId, EstadoGeneral nuevoEstado);
        Task<List<TipoConsulta>> ListarTipoConsultasPorEstadoAsync(EstadoGeneral estado);
    }
}
