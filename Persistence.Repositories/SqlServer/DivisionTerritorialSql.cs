using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class DivisionTerritorialSql(IDataAccess iDataAccess) : IDivisionTerrritorial
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiDivisionTerritorialExisteAsync(string nombre, string tipo)
        {
            const string spName = "dbo.SpVerificarExistenciaDivisionTerritorial";
            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            // Se pasa el tipo (sector) y el nombre para la verificación combinada
            sqlComando.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.NVarChar, 100) { Value = nombre });
            sqlComando.Parameters.Add(new SqlParameter("@Tipo", SqlDbType.NVarChar, 50) { Value = tipo });

            var resultado = await sqlComando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<DivisionTerritorial>> BuscarDivisionTerritorialAsync(int? divisionTerritorialId = null, string? tipo = null, EstadoGeneral? estado = null)
        {
            const string spName = "dbo.SpBuscarDivisionTerritorial";
            List<DivisionTerritorial> divisiones = [];

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@DivisionTerritorialID", SqlDbType.Int) { Value = (object?)divisionTerritorialId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Tipo", SqlDbType.NVarChar, 50) { Value = (object?)tipo ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                divisiones.Add(new DivisionTerritorial
                {
                    DivisionTerritorialID = reader.GetInt32(reader.GetOrdinal("DivisionTerritorialID")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
                    Distrito = reader.GetString(reader.GetOrdinal("Distrito")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return divisiones;
        }

        public async Task<int> CrearDivisionTerritorialAsync(DivisionTerritorial divisionTerritorial)
        {
            const string spName = "dbo.SpCrearDivisionTerritorial";
            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.NVarChar, 100) { Value = divisionTerritorial.Nombre });
            sqlComando.Parameters.Add(new SqlParameter("@Tipo", SqlDbType.NVarChar, 50) { Value = divisionTerritorial.Tipo });
            sqlComando.Parameters.Add(new SqlParameter("@Distrito", SqlDbType.NVarChar, 50) { Value = divisionTerritorial.Distrito });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)divisionTerritorial.Estado });

            var idDivision = await sqlComando.ExecuteScalarAsync();
            return Convert.ToInt32(idDivision);
        }

        public async Task EditarDivisionTerritorialAsync(DivisionTerritorial divisionTerritorial)
        {
            const string spName = "dbo.SpEditarDivisionTerritorial";
            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@DivisionTerritorialID", SqlDbType.Int) { Value = divisionTerritorial.DivisionTerritorialID });
            sqlComando.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.NVarChar, 100) { Value = divisionTerritorial.Nombre });
            sqlComando.Parameters.Add(new SqlParameter("@Tipo", SqlDbType.NVarChar, 50) { Value = divisionTerritorial.Tipo });
            sqlComando.Parameters.Add(new SqlParameter("@Distrito", SqlDbType.NVarChar, 50) { Value = divisionTerritorial.Distrito });

            await sqlComando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoDivisionTerritorialAsync(int divisionTerritorialId, EstadoGeneral nuevoEstado)
        {
            const string spName = "dbo.SpCambiarEstadoDivisionTerritorial";
            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@DivisionTerritorialID", SqlDbType.Int) { Value = divisionTerritorialId });
            sqlComando.Parameters.Add(new SqlParameter("@NuevoEstado", SqlDbType.Int) { Value = (int)nuevoEstado });

            await sqlComando.ExecuteNonQueryAsync();
        }
    }
}
