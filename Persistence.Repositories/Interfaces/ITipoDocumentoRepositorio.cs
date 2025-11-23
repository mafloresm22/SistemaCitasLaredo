using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface ITipoDocumentoRepositorio
    {
        Task<bool> VerificarSiTipoDocumentoExistePorDescripcionAsync(string nombreTipoDocumento);
        Task<IEnumerable<TipoDocumento>> BuscarTipoDocumentoAsync(
            int? tipoDocumentoId = null,
            string? descripcion = null,
            EstadoGeneral? estado = null);
        Task<int> CrearTipoDocumentoAsync(TipoDocumento tipoDocumento);
        Task EditarTipoDocumentoAsync(TipoDocumento tipoDocumento);
        Task CambiarEstadoTipoDocumentoAsync(int tipoDocumentoId, EstadoGeneral nuevoEstado);
        Task<List<TipoDocumento>> ListarTipoDocumentosPorEstadoAsync(EstadoGeneral estado);
    }
}
