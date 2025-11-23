using Layer.Domain.Entities;


namespace Persistence.Repositories.Interfaces
{
    public interface ITurnoConstanteRepositorio
    {
        Task<bool> VerificarSiTurnoConstanteExisteAsync(string descripcion, string valor);
        Task<IEnumerable<TurnoConstante>> BuscarTurnoConstanteAsync(int? turnoConstanteId = null, int? grupoId = null, string? valor = null, string? descripcion = null, string? turno = null);
        Task<int> CrearTurnoConstanteAsync(TurnoConstante turnoConstante);
        Task EditarTurnoConstanteAsync(TurnoConstante turnoConstante);
    }
}
