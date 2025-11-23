using Layer.Domain.Entities;
using Layer.Domain.Enums;


namespace Persistence.Repositories.Interfaces
{
    public interface ITipoContratoRepositorio
    {
        Task<bool> VerificarSiTipoContratoExisteAsync(string descripcion);
        Task<IEnumerable<TipoContrato>> BuscarTipoContratoAsync(int? tipoContratoId = null, string? descripcion = null, EstadoGeneral? estado = null);
        Task<int> CrearTipoContratoAsync(TipoContrato tipoContrato);
        Task EditarTipoContratoAsync(TipoContrato tipoContrato);
        Task CambiarEstadoTipoContratoAsync(int tipoContratoId, EstadoGeneral nuevoEstado);
        Task<List<TipoContrato>> ListarTipoContratoPorEstadoAsync(EstadoGeneral estado);
    }
}
