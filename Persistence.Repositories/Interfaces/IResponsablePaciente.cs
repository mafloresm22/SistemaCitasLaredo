using Layer.Domain.Entities;
using Layer.Domain.Enums;
using static Layer.Domain.Entities.ResponsablePaciente;

namespace Persistence.Repositories.Interfaces
{
    public interface IResponsablePaciente
    {
        Task<bool> VerificarSiResponsablePacienteExisteAsync(string responsableIdString, string pacienteIdString);
        Task<IEnumerable<ResponsablePaciente>> BuscarResponsablePacienteAsync(int? responsableId = null, int? pacienteId = null, EstadoGeneral? estado = null);
        Task<int> CrearResponsablePacienteAsync(ResponsablePaciente responsablePaciente);
        Task EditarResponsablePacienteAsync(ResponsablePaciente responsablePaciente);
        Task CambiarEstadoResponsablePacienteAsync(int responsableId, int pacienteId, EstadoGeneral nuevoEstado);
        Task<IEnumerable<PacienteACargo>> ListarPacientesACargoAsync(int usuarioId);

    }
}
