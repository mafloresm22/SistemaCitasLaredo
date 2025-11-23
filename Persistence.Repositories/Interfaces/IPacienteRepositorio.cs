using Layer.Domain.Entities;
using Layer.Domain.Enums;
using static Layer.Domain.Entities.Paciente;

namespace Persistence.Repositories.Interfaces
{
    public interface IPacienteRepositorio
    {
        Task<bool> VerificarSiPacienteExistePorNumeroDocumentoAsync(string numeroDocumento);
        Task<IEnumerable<Paciente>>BuscarPacienteAsync(int? pacienteId = null, string? numeroDocumento = null, string? numeroHistoriaClinica = null, EstadoPaciente? estado = null);
        Task<IEnumerable<Paciente>> BuscarPacienteParaRegistroAsync(
           string? numeroDocumento = null,
           string? numeroHistoriaClinica = null,
           DateTime? fechaNacimiento = null);
        Task<int> CrearPacienteAsync(Paciente paciente);
        Task EditarPacienteAsync(Paciente paciente);
        Task EditarPacienteMovilAsync(int pacienteId, string? telefono = null, int? divisionTerritorialID = null, string? direccion = null, string? correo = null);
        Task CambiarEstadoPacienteAsync(int pacienteId, EstadoPaciente nuevoEstado);
        Task<List<Paciente>> ListarPacientesPorEstadoAsync(EstadoPaciente estado);
        Task<PacienteRegistroMovilResponse> ActivarPacienteMovilAsync(
            // Parámetros de validación de identidad
            string numeroHistoriaClinica,
            DateTime fechaNacimiento,

            // Parámetros de edición/actualización de datos del Paciente
            int pacienteTipoDocumentoID,
            string numeroDocumento,
            char sexo,
            string telefono,
            int divisionTerritorialID,
            string direccion,
            // Parámetros de Creación de Usuario
            string correo,
            byte[] passwordHash,
            byte[] passwordSalt
            );
        Task<PacienteRegistroMovilResponse> RegistrarPacienteDependienteResponsableAsync(
            // Datos para validar identidad
            string numeroHistoriaClinica,
            DateTime fechaNacimiento,

            // Datos del paciente a actualizar
            int pacienteTipoDocumentoID,
            string numeroDocumento,
            char sexo,
            string telefono,
            int divisionTerritorialID,
            string direccion,

            // Datos para ResponsablePaciente
            int responsableUsuarioID,
            int tipoFamiliarID
        );

        Task RegistrarResponsablePacienteAsync(int responsableUsuarioId, int pacienteACargoId, int parentesco);
        Task<bool> VerificarResponsablePacienteAsync(int responsableUsuarioId, int pacienteACargoId);
        Task<int?> ObtenerUsuarioIdPorPacienteIdAsync(int pacienteId);

        //Task<IEnumerable<Paciente>> ObtenerDependientesPorUsuarioIdAsync(int usuarioId);
        //Task DesactivarResponsablePacienteAsync(int responsableUsuarioId, int pacienteACargoId);
    }
}
