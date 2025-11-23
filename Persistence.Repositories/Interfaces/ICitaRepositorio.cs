using Layer.Domain.Entities;
using Layer.Domain.Enums;
using static Layer.Domain.Entities.Cita;

namespace Persistence.Repositories.Interfaces
{
    public interface ICitaRepositorio
    {
        Task<bool> VerificarSiCitaExisteAsync(int citaDoctorConsultorioHorarioID, DateTime fechaCita, TimeSpan horaInicio, TimeSpan horaFin);
        Task<IEnumerable<Cita>> BuscarCitasAsync(int? citaId = null, string? codigoTicket = null, DateTime? fechaCita = null, DateTime? fechaInicio = null, DateTime? fechaFin = null, EstadoCita? estado = null);
        Task<IEnumerable<Cita>> BuscarCitasPorTicketAsync(string codigoTicket);
        Task<string> CrearCitaAsync(Cita cita);
        Task EditarCitaAsync(Cita cita);
        Task CambiarEstadoCitaAsync(int citaId, EstadoCita nuevoEstado);
        Task<List<Cita>> ListarCitasPorEstadoAsync(EstadoCita estado);
        Task<List<Cita>> ListarCitasPorUsuarioAsync(int usuarioId);
        Task AnularCitaAsync(string codigoTicket);
        Task<(decimal MontoEspecialidad, decimal DescuentoPorcentaje)> CalcularMontoCitaAsync(int doctorConsultorioHorarioId, int tipoConsultaId);
        Task<bool> VerificarRangoHorarioDoctorAsync(int doctorConsultorioHorarioId, TimeSpan horaInicio, TimeSpan horaFin);
        Task EditarCitaPagoAsync(string codigoTicket, int tipoConsultaId, int motivoConsultaId, decimal monto);
        Task<IEnumerable<CitasPacienteUsuario>> ListarCitasUsuarioYResponsableAsync(int usuarioActualID);
    }
}
