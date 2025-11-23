using Layer.Domain.Entities;
using Layer.Domain.Enums;

namespace Persistence.Repositories.Interfaces
{
    public interface IDivisionTerrritorial
    {
        Task<bool> VerificarSiDivisionTerritorialExisteAsync(string nombre, string sector);
        Task<IEnumerable<DivisionTerritorial>> BuscarDivisionTerritorialAsync(int? DivisionTerritorialId = null, string? sector = null, EstadoGeneral? estado = null);
        Task<int> CrearDivisionTerritorialAsync(DivisionTerritorial DivisionTerritorial);
        Task EditarDivisionTerritorialAsync(DivisionTerritorial DivisionTerritorial);
        Task CambiarEstadoDivisionTerritorialAsync(int DivisionTerritorialId, EstadoGeneral nuevoEstado);
    }
}
