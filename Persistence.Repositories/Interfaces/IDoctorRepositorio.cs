using Layer.Domain.Entities;
using Layer.Domain.Enums;
using static Layer.Domain.Entities.Doctor;

namespace Persistence.Repositories.Interfaces
{
    public interface IDoctorRepositorio
    {
        Task<bool> VerificarSiDoctorExistePorNumeroDocumentoAsync(string numeroDocumento);
        Task<IEnumerable<Doctor>> BuscarDoctorAsync(int? doctorId = null, int? doctorEspecialidadId = null, int? doctorTipoContratoId = null, string? numeroDocumento = null, EstadoDoctor? estado = null);
        Task<IEnumerable<DoctorBusquedaPorNombre>> BuscarDoctorPorNombreAsync(string doctorNombre);
        Task<int> CrearDoctorAsync(Doctor doctor);
        Task EditarDoctorAsync(Doctor doctor);
        Task CambiarEstadoDoctorAsync(int doctorId, EstadoDoctor nuevoEstado);
        Task<List<Doctor>> ListarDoctoresPorEstadoAsync(EstadoDoctor estado);
        Task<List<Doctor>> ListarDoctoresPorEspecialidad(int especialidadId);
    }
}
