using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class TipoContratoSqlServer(IDataAccess iDataAccess) : ITipoContratoRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiTipoContratoExisteAsync(string descripcion)
        {
            const string spVerificarTipoContratoExiste = "dbo.SpVerificarTipoContratoExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarTipoContratoExiste);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = descripcion });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
        public async Task<IEnumerable<TipoContrato>> BuscarTipoContratoAsync(int? tipoContratoId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            // Usando el SP genérico de búsqueda
            const string spBuscarTipoContrato = "dbo.SpBuscarTipoContrato";
            List<TipoContrato> tiposContrato = [];

            using var comando = _iDataAccess.CrearComando(spBuscarTipoContrato);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@TipoContratoID", SqlDbType.Int) { Value = (object?)tipoContratoId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 50) { Value = (object?)descripcion ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tiposContrato.Add(new TipoContrato
                {
                    TipoContratoID = reader.GetInt32(reader.GetOrdinal("TipoContratoID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return tiposContrato;
        }

        public async Task<int> CrearTipoContratoAsync(TipoContrato tipoContrato)
        {
            const string spCrearTipoContrato = "dbo.SpCrearTipContrato";

            using var comando = _iDataAccess.CrearComando(spCrearTipoContrato);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 50) { Value = tipoContrato.Descripcion });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)tipoContrato.Estado });

            // ExecuteScalarAsync devuelve el ID insertado por SCOPE_IDENTITY()
            var idTipoContrato = await sqlComando.ExecuteScalarAsync();

            return Convert.ToInt32(idTipoContrato);
        }

        public async Task EditarTipoContratoAsync(TipoContrato tipoContrato)
        {
            const string spEditarTipoContrato = "dbo.SpEditarTipoContrato";

            using var comando = _iDataAccess.CrearComando(spEditarTipoContrato);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@TipoContratoID", SqlDbType.Int) { Value = tipoContrato.TipoContratoID });
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 50) { Value = tipoContrato.Descripcion });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)tipoContrato.Estado });

            await sqlComando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoTipoContratoAsync(int tipoContratoId, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoTipoContrato = "dbo.SpCambiarEstadoTipoContrato";

            using var comando = _iDataAccess.CrearComando(spCambiarEstadoTipoContrato);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@TipoContratoID", SqlDbType.Int) { Value = tipoContratoId });
            sqlComando.Parameters.Add(new SqlParameter("@NuevoEstado", SqlDbType.Int) { Value = (int)nuevoEstado });

            await sqlComando.ExecuteNonQueryAsync();
        }

        public async Task<List<TipoContrato>> ListarTipoContratoPorEstadoAsync(EstadoGeneral estado)
        {
            // Reutilizamos el método BuscarTipoContratoAsync, pasando solo el estado.
            // Los demás parámetros se mantienen en sus valores por defecto (null).
            var tiposContrato = await BuscarTipoContratoAsync(
                tipoContratoId: null,
                descripcion: null,
                estado: estado
            );

            // Retornamos la lista convertida de la IEnumerable<TipoContrato> a List<TipoContrato>
            return tiposContrato.ToList();
        }
    }
}
