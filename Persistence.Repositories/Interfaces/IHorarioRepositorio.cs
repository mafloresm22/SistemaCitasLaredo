using Layer.Domain.Entities;
using static Layer.Domain.Entities.Horario;

namespace Persistence.Repositories.Interfaces
{
    public interface IHorarioRepositorio
    {
        Task<int> CrearHorarioAsync(Horario horario);
        Task EditarHorarioAsync(Horario horario);
        Task<IEnumerable<Horario>> ListarHorariosAsync();
        Task<IEnumerable<Horario>> BuscarHorarioAsync(
            int? horarioId = null,
            int? turnoConstanteId = null,
            string? doctorNombreCompleto = null,
            DateTime? fecha = null
        );
        Task<IEnumerable<HorarioFiltroDto>> BuscarHorarioPorFiltroAsync(
            int? horarioId = null,
            string? doctorBusqueda = null,
            DateTime? fecha = null,
            int? especialidadId = null
        );

        Task<bool> VerificarTraslapeAsync(int horarioDoctor, DateTime fecha, int turnoConstante, TimeSpan horaInicio, TimeSpan horaFin, int? horarioId = null);
        Task<bool> VerificarTraslapeAsyncDos(Horario horario);

    }
}
