using Layer.Domain.Entities;


namespace Persistence.Repositories.Interfaces
{
    public interface IConstanteRepositorio
    {
        Task<bool> VerificarSiConstanteExisteAsync(string descripcion, string valor);
        Task<IEnumerable<Constante>> BuscarConstanteAsync(int? constanteId = null, int? grupoId = null, string? valor = null, string? descripcion = null);
        Task<int> CrearConstanteAsync(Constante Constante);
        Task EditarConstanteAsync(Constante Constante);
    }
}
