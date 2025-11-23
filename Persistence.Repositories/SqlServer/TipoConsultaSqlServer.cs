using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;


namespace Persistence.Repositories.SqlServer
{
    public class TipoConsultaSqlServer(IDataAccess iDataAccess) : ITipoConsultaRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiTipoConsultaExistePorDescripcionAsync(string nombreTipoConsulta)
        {
            const string spVerificarTipoConsultaExistente = "dbo.SpVerificarTipoConsultaExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarTipoConsultaExistente);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = nombreTipoConsulta });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<TipoConsulta>> BuscarTipoConsultaAsync(int? tipoConsultaId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            const string spBuscarTipoConsulta = "dbo.SpBuscarTipoConsulta";
            List<TipoConsulta> tipoConsultas = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarTipoConsulta);
            comando.Parameters.Add(new SqlParameter("@TipoConsultaID", SqlDbType.Int) { Value = (object?)tipoConsultaId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tipoConsultas.Add(new TipoConsulta
                {
                    TipoConsultaID = reader.GetInt32(reader.GetOrdinal("TipoConsultaID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return tipoConsultas;
        }

        public async Task<int> CrearTipoConsultaAsync(TipoConsulta tipoDocumento)
        {
            const string spCrearTipoConsulta = "dbo.SpCrearTipoConsulta";
            using var dbComando = _iDataAccess.CrearComando(spCrearTipoConsulta);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = tipoDocumento.Descripcion });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)tipoDocumento.Estado });
            var idTipoConsulta = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idTipoConsulta);
        }

        public async Task EditarTipoConsultaAsync(TipoConsulta tipoDocumento)
        {
            const string spEditarTipoConsulta = "dbo.SpEditarTipoConsulta";
            using var dbComando = _iDataAccess.CrearComando(spEditarTipoConsulta);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@TipoConsultaID", SqlDbType.Int) { Value = tipoDocumento.TipoConsultaID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = tipoDocumento.Descripcion });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoTipoConsultaAsync(int tipoConsultaId, EstadoGeneral estado)
        {
            const string spCambiarEstadoTipoConsulta = "dbo.SpCambiarEstadoTipoConsulta";

            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoTipoConsulta);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@TipoConsultaID", SqlDbType.Int) { Value = tipoConsultaId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            await comando.ExecuteNonQueryAsync();
        }

        public async Task<List<TipoConsulta>> ListarTipoConsultasPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarTipoConsultaPorEstado = "dbo.SpListarTipoConsultaPorEstado";
            List<TipoConsulta> listaTipoConsulta = [];

            using var dbComando = _iDataAccess.CrearComando(spListarTipoConsultaPorEstado);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                listaTipoConsulta.Add(new TipoConsulta
                {
                    TipoConsultaID = reader.GetInt32(reader.GetOrdinal("TipoConsultaID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                });
            }
            return listaTipoConsulta;
        }
    }
}
