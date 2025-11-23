using Layer.Domain.Entities;
using Layer.Domain.Enums;
using static Layer.Domain.Entities.DoctorConsultorioHorario;

namespace Persistence.Repositories.Interfaces
{
    public interface IDoctorConsultorioHorarioRepositorio
    {
        Task<int> CrearAsignacionAsync(DoctorConsultorioHorario asignacion);

        Task EditarAsignacionAsync(DoctorConsultorioHorario asignacion);

        Task CambiarEstadoAsignacionAsync(int doctorConsultorioHorarioID, EstadoGeneral nuevoEstado);

        Task<bool> VerificarExistenciaAsync(int doctorID, int consultorioID, int horarioID);

        Task<IEnumerable<DoctorConsultorioHorario>> BuscarAsignacionesAsync(
            int? doctorConsultorioHorarioID = null,
            int? doctorID = null,
            int? consultorioID = null,
            int? horarioID = null,
            EstadoGeneral? estado = null
        );

        Task<IEnumerable<DoctorConsultorioHorario>> ListarPorPeriodoYEstadoAsync(
            int? periodoID = null,
            EstadoGeneral? estado = null
        );
        Task<IEnumerable<SlotHorarioDisponible>> ListarSlotsDisponiblesAsync(
            int especialidadID,
            int? doctorID,
            string turno,
            DateTime fechaCita
        );

        Task<bool> VerificarRangoHorarioAsync(int doctorConsultorioHorarioID, TimeSpan horaInicio, TimeSpan horaFin);
    }
}
