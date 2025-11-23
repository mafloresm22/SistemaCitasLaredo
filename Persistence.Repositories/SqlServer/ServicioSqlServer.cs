using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class ServicioSqlServer (IDataAccess iDataAccess) : IServicioRepositorio 
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<IEnumerable<Servicio>> BuscarServiciosAsync(Servicio servicio)
        {
            const string sp = "dbo.SpBuscarServicio";
            List<Servicio> servicios = [];

            int? servicioID = servicio.ServicioID;
            int? servicioGrupoID = (servicio.Grupo.GrupoID > 0)
                ? servicio.Grupo.GrupoID
                : null;
            string? descripcion = servicio.Descripcion;
            int? estado = (int?)servicio.Estado;

            using var comando = (SqlCommand)_iDataAccess.CrearComando(sp);

            comando.Parameters.Add(new SqlParameter("@ServicioID", SqlDbType.Int) { Value = (object?)servicioID ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@ServicioGrupoID", SqlDbType.Int)
            {
                Value = (object?)servicioGrupoID ?? DBNull.Value
            });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                servicios.Add(new Servicio
                {
                    ServicioID = reader.GetInt32(reader.GetOrdinal("ServicioID")),
                    Grupo = new Grupo { Descripcion = reader.GetString(reader.GetOrdinal("Grupo")) },
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado")),
                });
            }

            return servicios;
        }


        public async Task CambiarEstadoServicioAsync(int servicioID, EstadoGeneral estado)
        {
            const string spCambiarEstadoServicio = "dbo.SpCambiarEstadoServicio";

            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoServicio);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@ServicioID", SqlDbType.Int) { Value = servicioID });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            await comando.ExecuteNonQueryAsync();
        }

        public async Task<int> CrearServicioAsync(Servicio servicio)
        {
            const string spCrearServicio = "dbo.SpCrearServicio";
            using var dbComando = _iDataAccess.CrearComando(spCrearServicio);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@ServicioGrupoID", SqlDbType.Int ) { Value = servicio.Grupo.GrupoID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = servicio.Descripcion });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)servicio.Estado });
            var idServicio = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idServicio);
        }

        public async Task EditarServicioAsync(Servicio servicio)
        {
            const string spEditarServicio = "dbo.SpEditarServicio";
            using var dbComando = _iDataAccess.CrearComando(spEditarServicio);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@ServicioID", SqlDbType.Int) { Value = servicio.ServicioID });
            comando.Parameters.Add(new SqlParameter("@ServicioGrupoID", SqlDbType.Int) { Value = servicio.Grupo.GrupoID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = servicio.Descripcion });
            var filasAfectadas = await comando.ExecuteNonQueryAsync();
        }

        public async Task<bool> VerificarServicioExistenteAsync(string descripcion)
        {
            const string spVerificarServicioExistente = "dbo.SpVerificarServicioExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarServicioExistente);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = descripcion });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
    }
}
