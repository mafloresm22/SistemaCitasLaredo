using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class CargoSqlServer(IDataAccess iDataAccess) : ICargoRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiCargoExisteAsync(string descripcion)
        {
            const string spVerificarCargoExiste = "dbo.SpVerificarCargoExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarCargoExiste);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = descripcion });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
        public async Task<IEnumerable<Cargo>> BuscarCargoAsync(int? cargoId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            const string spBuscarCargo = "dbo.SpBuscarCargo";
            List<Cargo> cargos = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarCargo);
            comando.Parameters.Add(new SqlParameter("@CargoID", SqlDbType.Int) { Value = (object?)cargoId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                cargos.Add(new Cargo
                {
                    CargoID = reader.GetInt32(reader.GetOrdinal("CargoID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return cargos;
        }
        public async Task<int> CrearCargoAsync(Cargo cargo)
        {
            const string spCrearCargo = "dbo.SpCrearCargo";
            using var dbComando = _iDataAccess.CrearComando(spCrearCargo);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = cargo.Descripcion });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)cargo.Estado });
            var idCargo = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idCargo);
        }
        public async Task EditarCargoAsync(Cargo cargo)
        {
            const string spEditarCargo = "dbo.SpEditarCargo";
            using var dbComando = _iDataAccess.CrearComando(spEditarCargo);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@CargoID", SqlDbType.Int) { Value = cargo.CargoID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = cargo.Descripcion });
            await comando.ExecuteNonQueryAsync();
        }
        public async Task CambiarEstadoCargoAsync(int cargoId, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoCargo = "dbo.SpCambiarEstadoCargo";

            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoCargo);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@CargoID", SqlDbType.Int) { Value = cargoId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });

            await comando.ExecuteNonQueryAsync();
        }
        public async Task<List<Cargo>> ListarCargosPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarCargosPorEstado = "dbo.SpListarCargosPorEstado";
            List<Cargo> cargos = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spListarCargosPorEstado);
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                cargos.Add(new Cargo
                {
                    CargoID = reader.GetInt32(reader.GetOrdinal("CargoID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                });
            }
            return cargos;
        }
    }
}
