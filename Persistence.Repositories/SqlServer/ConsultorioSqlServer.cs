using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class ConsultorioSqlServer(IDataAccess iDataAccess) : IConsultorioRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiConsultorioExistePorNumeroAsync(int numeroConsultorio)
        {
            const string spVerificarConsultorioExistente = "dbo.SpVerificarConsultorioExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarConsultorioExistente);
            comando.Parameters.Add(new SqlParameter("@Numero", SqlDbType.Int) { Value = numeroConsultorio });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
        public async Task<IEnumerable<Consultorio>> BuscarConsultorioAsync(int? consultorioId = null, int? numero = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            const string spBuscarConsultorio = "SpBuscarConsultorio";
            List<Consultorio> consultorios = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarConsultorio);
            comando.Parameters.Add(new SqlParameter("@ConsultorioID", SqlDbType.Int) { Value = (object?)consultorioId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Numero", SqlDbType.Int) { Value = (object?)numero ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                consultorios.Add(new Consultorio
                {
                    ConsultorioID = reader.GetInt32(reader.GetOrdinal("ConsultorioID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Piso = reader.GetInt32(reader.GetOrdinal("Piso")),
                    Numero = reader.GetInt32(reader.GetOrdinal("Numero")),
                    Capacidad = reader.GetInt32(reader.GetOrdinal("Capacidad")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return consultorios;
        }

        public async Task<int> CrearConsultorioAsync(Consultorio consultorio)
        {
            const string spCrearConsultorio = "dbo.SpCrearConsultorio";
            using var dbComando = _iDataAccess.CrearComando(spCrearConsultorio);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Piso", SqlDbType.Int) { Value = consultorio.Piso });
            comando.Parameters.Add(new SqlParameter("@Numero", SqlDbType.Int) { Value = consultorio.Numero });
            comando.Parameters.Add(new SqlParameter("@Capacidad", SqlDbType.Int) { Value = consultorio.Capacidad });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = consultorio.Descripcion });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)consultorio.Estado });
            var idConsultorio = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idConsultorio);
        }

        public async Task EditarConsultorioAsync(Consultorio consultorio)
        {
            const string spEditarConsultorio = "dbo.SpEditarConsultorio";
            using var dbComando = _iDataAccess.CrearComando(spEditarConsultorio);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@ConsultorioID", SqlDbType.Int) { Value = consultorio.ConsultorioID });
            comando.Parameters.Add(new SqlParameter("@Piso", SqlDbType.Int) { Value = consultorio.Piso });
            comando.Parameters.Add(new SqlParameter("@Numero", SqlDbType.Int) { Value = consultorio.Numero });
            comando.Parameters.Add(new SqlParameter("@Capacidad", SqlDbType.Int) { Value = consultorio.Capacidad });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = consultorio.Descripcion });
            await comando.ExecuteNonQueryAsync();
        }
        public async Task CambiarEstadoConsultorioAsync(int consultorioID, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoConsultorio = "dbo.SpCambiarEstadoConsultorio";
            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoConsultorio);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@ConsultorioID", SqlDbType.Int) { Value = consultorioID });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });
            await comando.ExecuteNonQueryAsync();
        }
        public async Task<List<Consultorio>> ListarConsultoriosPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarConsultoriosPorEstado = "dbo.SpListarConsultoriosPorEstado";
            using var dbComando = _iDataAccess.CrearComando(spListarConsultoriosPorEstado);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });
            using var reader = await comando.ExecuteReaderAsync();
            var consultorios = new List<Consultorio>();
            while (await reader.ReadAsync())
            {
                var consultorio = new Consultorio
                {
                    ConsultorioID = reader.GetInt32(reader.GetOrdinal("ConsultorioID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Piso = reader.GetInt32(reader.GetOrdinal("Piso")),
                    Numero = reader.GetInt32(reader.GetOrdinal("Numero")),
                    Capacidad = reader.GetInt32(reader.GetOrdinal("Capacidad"))
                };
                consultorios.Add(consultorio);
            }
            return consultorios;
        }
    }
}
