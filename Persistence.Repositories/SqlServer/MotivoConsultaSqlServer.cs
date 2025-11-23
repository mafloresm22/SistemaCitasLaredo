using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;


namespace Persistence.Repositories.SqlServer
{
    public class MotivoConsultaSqlServer(IDataAccess iDataAccess) : IMotivoConsultaRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiMotivoConsultaExistePorDescripcionAsync(string nombreMotivoConsulta)
        {
            const string spVerificarMotivoConsultaExistente = "dbo.SpVerificarMotivoConsultaExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarMotivoConsultaExistente);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = nombreMotivoConsulta });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<MotivoConsulta>> BuscarMotivoConsultaAsync(int? motivoConsultaId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            const string spBuscarMotivoConsulta = "dbo.SpBuscarMotivoConsulta";
            List<MotivoConsulta> motivoConsultas = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarMotivoConsulta);
            comando.Parameters.Add(new SqlParameter("@MotivoConsultaID", SqlDbType.Int) { Value = (object?)motivoConsultaId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                motivoConsultas.Add(new MotivoConsulta
                {
                    MotivoConsultaID = reader.GetInt32(reader.GetOrdinal("MotivoConsultaID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return motivoConsultas;
        }
        public async Task<int> CrearMotivoConsultaAsync(MotivoConsulta tipoDocumento)
        {
            const string spCrearMotivoConsulta = "dbo.SpCrearMotivoConsulta";
            using var dbComando = _iDataAccess.CrearComando(spCrearMotivoConsulta);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = tipoDocumento.Descripcion });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)tipoDocumento.Estado });
            var idMotivoConsulta = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idMotivoConsulta);
        }

        public async Task EditarMotivoConsultaAsync(MotivoConsulta tipoDocumento)
        {
            const string spEditarMotivoConsulta = "dbo.SpEditarMotivoConsulta";
            using var dbComando = _iDataAccess.CrearComando(spEditarMotivoConsulta);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@MotivoConsultaID", SqlDbType.Int) { Value = tipoDocumento.MotivoConsultaID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = tipoDocumento.Descripcion });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoMotivoConsultaAsync(int motivoConsultaId, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoMotivoConsulta = "dbo.SpCambiarEstadoMotivoConsulta";

            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoMotivoConsulta);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@MotivoConsultaID", SqlDbType.Int) { Value = motivoConsultaId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });

            await comando.ExecuteNonQueryAsync();
        }
        public async Task<List<MotivoConsulta>> ListarMotivoConsultasPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarMotivoConsultaPorEstado = "dbo.SpListarMotivoConsultasPorEstado";
            List<MotivoConsulta> listaMotivoConsulta = [];

            using var dbComando = _iDataAccess.CrearComando(spListarMotivoConsultaPorEstado);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                listaMotivoConsulta.Add(new MotivoConsulta
                {
                    MotivoConsultaID = reader.GetInt32(reader.GetOrdinal("MotivoConsultaID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                });
            }
            return listaMotivoConsulta;
        }
    }
}
