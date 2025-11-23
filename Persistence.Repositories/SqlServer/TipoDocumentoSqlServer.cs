using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;


namespace Persistence.Repositories.SqlServer
{
    public class TipoDocumentoSqlServer(IDataAccess iDataAccess) : ITipoDocumentoRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiTipoDocumentoExistePorDescripcionAsync(string nombreTipoDocumento)
        {
            const string spVerificarTipoDocumentoExistente = "dbo.SpVerificarTipoDocumentoExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarTipoDocumentoExistente);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = nombreTipoDocumento });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<TipoDocumento>> BuscarTipoDocumentoAsync(int? tipoDocumentoId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            const string spBuscarTipoDocumentoPorDescripcion = "dbo.SpBuscarTipoDocumento";
            List<TipoDocumento> tipoDocumentos = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarTipoDocumentoPorDescripcion);
            comando.Parameters.Add(new SqlParameter("@TipoDocumentoID", SqlDbType.Int) { Value = (object?)tipoDocumentoId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tipoDocumentos.Add(new TipoDocumento
                {
                    TipoDocumentoID = reader.GetInt32(reader.GetOrdinal("TipoDocumentoID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return tipoDocumentos;
        }
        public async Task<int> CrearTipoDocumentoAsync(TipoDocumento tipoDocumento)
        {
            const string spCrearTipoDocumento = "dbo.SpCrearTipoDocumento";
            using var dbComando = _iDataAccess.CrearComando(spCrearTipoDocumento);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = tipoDocumento.Descripcion });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)tipoDocumento.Estado });

            var idTipoDocumento = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idTipoDocumento);
        }

        public async Task EditarTipoDocumentoAsync(TipoDocumento tipoDocumento)
        {
            const string spEditarTipoDocumento = "dbo.SpEditarTipoDocumento";
            using var dbComando = _iDataAccess.CrearComando(spEditarTipoDocumento);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@TipoDocumentoID", SqlDbType.Int) { Value = tipoDocumento.TipoDocumentoID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = tipoDocumento.Descripcion });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoTipoDocumentoAsync(int tipoDocumentoId, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoTipoDocumento = "dbo.SpCambiarEstadoTipoDocumento";

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spCambiarEstadoTipoDocumento);
            comando.Parameters.Add(new SqlParameter("@TipoDocumentoID", SqlDbType.Int) { Value = tipoDocumentoId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });

            await comando.ExecuteNonQueryAsync();
        }

        public async Task<List<TipoDocumento>> ListarTipoDocumentosPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarTipoDocumentoPorEstado = "dbo.SpListarTipoDocumentosPorEstado";
            List<TipoDocumento> listaTipoDocumento = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spListarTipoDocumentoPorEstado);
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                listaTipoDocumento.Add(new TipoDocumento
                {
                    TipoDocumentoID = reader.GetInt32(reader.GetOrdinal("TipoDocumentoID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                });
            }
            return listaTipoDocumento;
        }
    }
}
