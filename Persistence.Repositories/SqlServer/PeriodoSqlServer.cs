using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;


namespace Persistence.Repositories.SqlServer
{
    public class PeriodoSqlServer(IDataAccess iDataAccess) : IPeriodoRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiPeriodoExistePorDescripcionAsync(string descripcionPeriodo)
        {
            const string spVerificarPeriodoExistente = "dbo.SpVerificarPeriodoExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarPeriodoExistente);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 6) { Value = descripcionPeriodo });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<Periodo>> BuscarPeriodoAsync(int? periodoId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            const string spBuscarPeriodo = "dbo.SpBuscarPeriodo";
            List<Periodo> periodos = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarPeriodo);
            comando.Parameters.Add(new SqlParameter("@PeriodoID", SqlDbType.Int) { Value = (object?)periodoId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 6) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                periodos.Add(new Periodo()
                {
                    PeriodoID = reader.GetInt32(reader.GetOrdinal("PeriodoID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    FechaInicio = reader.GetDateTime(reader.GetOrdinal("FechaInicio")).Date,
                    FechaFin = reader.GetDateTime(reader.GetOrdinal("FechaFin")).Date,
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return periodos;
        }

        public async Task CrearPeriodoAsync(int anio)
        {
            const string spCrearPeriodo = "dbo.SpCrearPeriodo";
            using var dbComando = _iDataAccess.CrearComando(spCrearPeriodo);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Anio", SqlDbType.Int) { Value = anio });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoPeriodoAsync(int periodoId, EstadoGeneral estado)
        {
            const string spCambiarEstadoPeriodo = "dbo.SpCambiarEstadoPeriodo";
            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoPeriodo);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@PeriodoID", SqlDbType.Int) { Value = periodoId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task<List<Periodo>> ListarPeriodosPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarPeriodosPorEstado = "dbo.SpListarPeriodosPorEstado";
            List<Periodo> periodos = [];

            using var dbComando = _iDataAccess.CrearComando(spListarPeriodosPorEstado);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                periodos.Add(new Periodo
                {
                    PeriodoID = reader.GetInt32(reader.GetOrdinal("PeriodoID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    FechaInicio = reader.GetDateTime(reader.GetOrdinal("FechaInicio")).Date,
                    FechaFin = reader.GetDateTime(reader.GetOrdinal("FechaFin")).Date,
                });
            }
            return periodos;
        }
    }
}
