using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;
using static Layer.Domain.Entities.ResponsablePaciente;

namespace Persistence.Repositories.SqlServer
{
    public class ResponsablePacienteSql(IDataAccess iDataAccess) : IResponsablePaciente
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        // Se asume que la interfaz se adaptó a: Task<bool> VerificarSiResponsablePacienteExisteAsync(int responsableId, int pacienteId)
        public async Task<bool> VerificarSiResponsablePacienteExisteAsync(string responsableIdString, string pacienteIdString)
        {
            const string spName = "dbo.SpVerificarExistenciaResponsablePaciente";

            // Asumimos que los strings de entrada son IDs y los parseamos.
            if (!int.TryParse(responsableIdString, out int responsableId) || !int.TryParse(pacienteIdString, out int pacienteId))
            {
                return false;
            }

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@ResponsableID", SqlDbType.Int) { Value = responsableId });
            sqlComando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = pacienteId });

            var resultado = await sqlComando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        // Se asume que la interfaz se adaptó a: Task<IEnumerable<ResponsablePaciente>> BuscarResponsablePacienteAsync(int? responsableId, int? pacienteId, EstadoGeneral? estado)
        public async Task<IEnumerable<ResponsablePaciente>> BuscarResponsablePacienteAsync(int? responsableId = null, int? pacienteId = null, EstadoGeneral? estado = null)
        {
            const string spName = "dbo.SpBuscarResponsablePaciente";
            List<ResponsablePaciente> relaciones = [];

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@ResponsableID", SqlDbType.Int) { Value = (object?)responsableId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = (object?)pacienteId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                relaciones.Add(new ResponsablePaciente
                {
                    Usuario = new Usuario { UsuarioID = reader.GetInt32(reader.GetOrdinal("ResponsableID")), UsuarioNombre = reader.GetString(reader.GetOrdinal("ResponsableUsuarioNombre")) },
                    Paciente = new Paciente { PacienteID = reader.GetInt32(reader.GetOrdinal("PacienteID")), Nombres = reader.GetString(reader.GetOrdinal("PacienteNombres")), Paterno = reader.GetString(reader.GetOrdinal("PacientePaterno")) },
                    Parentesco = reader.IsDBNull(reader.GetOrdinal("Parentesco")) ? null : reader.GetString(reader.GetOrdinal("Parentesco")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return relaciones;
        }

        public async Task<int> CrearResponsablePacienteAsync(ResponsablePaciente responsablePaciente)
        {
            const string spName = "dbo.SpCrearResponsablePaciente";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@ResponsableID", SqlDbType.Int) { Value = responsablePaciente.Usuario.UsuarioID });
            sqlComando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = responsablePaciente.Paciente.PacienteID });
            sqlComando.Parameters.Add(new SqlParameter("@Parentesco", SqlDbType.NVarChar, 50) { Value = (object?)responsablePaciente.Parentesco ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)responsablePaciente.Estado });

            await sqlComando.ExecuteScalarAsync();
            return responsablePaciente.Paciente.PacienteID;
        }

        public async Task EditarResponsablePacienteAsync(ResponsablePaciente responsablePaciente)
        {
            const string spName = "dbo.SpEditarResponsablePaciente";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@ResponsableID", SqlDbType.Int) { Value = responsablePaciente.Usuario.UsuarioID });
            sqlComando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = responsablePaciente.Paciente.PacienteID });
            sqlComando.Parameters.Add(new SqlParameter("@Parentesco", SqlDbType.NVarChar, 50) { Value = (object?)responsablePaciente.Parentesco ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)responsablePaciente.Estado });

            await sqlComando.ExecuteNonQueryAsync();
        }

        // El método de la interfaz fue adaptado a Task CambiarEstadoResponsablePacienteAsync(int responsableId, int pacienteId, EstadoGeneral nuevoEstado)
        public async Task CambiarEstadoResponsablePacienteAsync(int responsableId, int pacienteId, EstadoGeneral nuevoEstado)
        {
            const string spName = "dbo.SpCambiarEstadoResponsablePaciente";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@ResponsableID", SqlDbType.Int) { Value = responsableId });
            sqlComando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = pacienteId });
            sqlComando.Parameters.Add(new SqlParameter("@NuevoEstado", SqlDbType.Int) { Value = (int)nuevoEstado });

            await sqlComando.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<PacienteACargo>> ListarPacientesACargoAsync(int usuarioId)
        {
            const string spName = "dbo.SpListarPacientesACargoPorUsuario";
            List<PacienteACargo> pacientes = [];

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@UsuarioID", SqlDbType.Int) { Value = usuarioId });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                pacientes.Add(new PacienteACargo
                {
                    PacienteID = reader.GetInt32(reader.GetOrdinal("PacienteID")),
                    Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                    Materno = reader.GetString(reader.GetOrdinal("Materno")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                });
            }
            return pacientes;
        }

    }
}
