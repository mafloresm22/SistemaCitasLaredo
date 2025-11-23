using Layer.Domain.Entities;


namespace Persistence.Repositories.Interfaces
{
    public interface IGrupoRepositorio
    {
        Task<bool> VerificarSiGrupoExisteAsync(string descripcion);
        Task<IEnumerable<Grupo>> BuscarGrupoAsync(int? grupoId, string? descripcion = null);
        Task<int> CrearGrupoAsync(Grupo grupo);
        Task EditarGrupoAsync(Grupo grupo);
    }
}
