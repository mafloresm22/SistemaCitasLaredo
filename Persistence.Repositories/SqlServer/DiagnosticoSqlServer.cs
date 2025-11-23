using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;


namespace Persistence.Repositories.SqlServer
{
    public class DiagnosticoSqlServer(IDataAccess iDataAccess) : IDiagnosticoRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<IEnumerable<Diagnostico>> BuscarDiagnosticoAsync(int? diagnosticoId = null, int? citaId = null, int? pacienteId = null, DateTime? fechaRegistro = null, EstadoGeneral? estado = null)
        {
            const string spBuscarDiagnostico = "dbo.SpBuscarDiagnostico";
            List<Diagnostico> diagnosticos = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarDiagnostico);
            comando.Parameters.Add(new SqlParameter("@DiagnosticoID", SqlDbType.Int) { Value = (object?)diagnosticoId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@CitaID", SqlDbType.Int) { Value = (object?)citaId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = (object?)pacienteId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@FechaRegistro", SqlDbType.Date) { Value = (object?)fechaRegistro ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                diagnosticos.Add(new Diagnostico
                {
                    DiagnosticoID = reader.GetInt32(reader.GetOrdinal("DiagnosticoID")),
                    Cita = new Cita
                    {
                        CitaID = reader.GetInt32(reader.GetOrdinal("CitaID"))
                    },
                    Paciente = new Paciente
                    {
                        PacienteID = reader.GetInt32(reader.GetOrdinal("PacienteID")),
                        Nombres = reader.GetString(reader.GetOrdinal("PacienteNombre")),
                        Paterno = reader.GetString(reader.GetOrdinal("PacientePaterno")),
                        Materno = reader.GetString(reader.GetOrdinal("PacienteMaterno"))
                    },
                    DoctorConsultorioHorario = new DoctorConsultorioHorario
                    {
                        Doctor = new Doctor
                        {
                            DoctorID = reader.GetInt32(reader.GetOrdinal("DoctorID")),
                            Nombres = reader.GetString(reader.GetOrdinal("DoctorNombre")),
                            Paterno = reader.GetString(reader.GetOrdinal("DoctorPaterno")),
                            Materno = reader.GetString(reader.GetOrdinal("DoctorMaterno"))
                        },
                    },
                    Descripcion = reader.GetString(reader.GetOrdinal("Diagnostico")),
                    FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return diagnosticos;
        }

        public async Task<int> CrearDiagnosticoAsync(Diagnostico diagnostico)
        {
            const string spCrearDiagnostico = "dbo.SpCrearDiagnostico";
            using var dbComando = _iDataAccess.CrearComando(spCrearDiagnostico);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = diagnostico.Paciente.PacienteID });
            comando.Parameters.Add(new SqlParameter("@CitaID", SqlDbType.Int) { Value = diagnostico.Cita.CitaID });

            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 500) { Value = diagnostico.Descripcion });
            comando.Parameters.Add(new SqlParameter("@FechaRegistro", SqlDbType.DateTime) { Value = diagnostico.FechaRegistro });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)diagnostico.Estado });
            var idDiagnostico = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idDiagnostico);
        }

        public async Task EditarDiagnosticoAsync(Diagnostico diagnostico)
        {
            const string spEditarDiagnostico = "dbo.SpEditarDiagnostico";
            using var dbComando = _iDataAccess.CrearComando(spEditarDiagnostico);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@DiagnosticoID", SqlDbType.Int) { Value = diagnostico.DiagnosticoID });
            comando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = diagnostico.Paciente.PacienteID });
            comando.Parameters.Add(new SqlParameter("@CitaID", SqlDbType.Int) { Value = diagnostico.Cita.CitaID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 1000) { Value = diagnostico.Descripcion });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoDiagnosticoAsync(int diagnosticoId, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoDiagnostico = "dbo.SpCambiarEstadoDiagnostico";
            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoDiagnostico);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@DiagnosticoID", SqlDbType.Int) { Value = diagnosticoId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task<List<Diagnostico>> ListarDiagnosticosPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarDiagnosticosPorEstado = "dbo.SpListarDiagnosticosPorEstado";
            List<Diagnostico> diagnosticos = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spListarDiagnosticosPorEstado);
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                diagnosticos.Add(new Diagnostico
                {
                    DiagnosticoID = reader.GetInt32(reader.GetOrdinal("DiagnosticoID")),
                    Cita = new Cita { CitaID = reader.GetInt32(reader.GetOrdinal("CitaID")) },
                    Paciente = new Paciente { PacienteID = reader.GetInt32(reader.GetOrdinal("PacienteID")) },
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion"))
                });
            }
            return diagnosticos;
        }
    }
}
