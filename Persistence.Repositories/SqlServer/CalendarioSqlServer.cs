using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;


namespace Persistence.Repositories.SqlServer
{
    public class CalendarioSqlServer(IDataAccess iDataAccess) : ICalendario
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<IEnumerable<Calendario>> ListarMesesPorAnioAsync(int anio, int? mes = null)
        {
            const string spListarMeses = "dbo.SpListarPorAnioMes";
            List<Calendario> listaMeses = [];

            using var dbComando = _iDataAccess.CrearComando(spListarMeses);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@Anio", SqlDbType.Int) { Value = anio });
            comando.Parameters.Add(new SqlParameter
            {
                ParameterName = "@Mes",
                SqlDbType = SqlDbType.Int,
                IsNullable = true, // Explícitamente declaramos que acepta NULL
                Value = mes.HasValue ? (object)mes.Value : DBNull.Value // Asignamos el valor o DBNull
            });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                listaMeses.Add(new Calendario
                {
                    Anio = reader.GetInt32(reader.GetOrdinal("Anio")),
                    Mes = reader.GetInt32(reader.GetOrdinal("Mes")),
                });
            }
            return listaMeses;
        }

        public async Task<IEnumerable<Calendario>> ListarCalendarioPorPeriodoAsync(int periodoId)
        {

            const string spListarCalendarioPorPeriodo = "dbo.SpListarCalendarioPorPeriodo";
            List<Calendario> listaCalendario = [];
            using var dbComando = _iDataAccess.CrearComando(spListarCalendarioPorPeriodo);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@PeriodoID", SqlDbType.Int) { Value = periodoId });
            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                listaCalendario.Add(new Calendario
                {
                    Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                    Dia = reader.GetInt32(reader.GetOrdinal("Dia")),
                    Mes = reader.GetInt32(reader.GetOrdinal("Mes")),
                    Anio = reader.GetInt32(reader.GetOrdinal("Anio")),
                    Periodo = new Periodo
                    {
                        PeriodoID = reader.GetInt32(reader.GetOrdinal("CalendarioPeriodoId"))
                    } 
                });
            }
            return listaCalendario;
        }
    }
}
