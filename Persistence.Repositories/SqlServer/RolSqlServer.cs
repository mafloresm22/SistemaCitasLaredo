using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class RolSqlServer(IDataAccess iDataAccess) : IRolRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiRolExistePorDescripcionAsync(string nombreRol)
        {
            const string spVerificarRolExistente = "dbo.SpVerificarRolExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarRolExistente);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = nombreRol });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<Rol>> BuscarRolAsync(int? rolId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            const string spBuscarRol = "dbo.SpBuscarRol";
            List<Rol> roles = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarRol);
            comando.Parameters.Add(new SqlParameter("@RolID", SqlDbType.Int) { Value = (object?)rolId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                roles.Add(new Rol
                {
                    RolID = reader.GetInt32(reader.GetOrdinal("RolID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    //Mapeo completo: Leer int de SQL y castear a EstadoGeneral
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return roles;
        }

        public async Task<int> CrearRolAsync(Rol rol)
        {
            const string spCrearRol = "dbo.SpCrearRol";
            using var dbComando = _iDataAccess.CrearComando(spCrearRol);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = rol.Descripcion });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)rol.Estado });

            var idRol = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idRol);
        }

        public async Task EditarRolAsync(Rol rol)
        {
            const string spEditarRol = "dbo.SpEditarRol";
            using var dbComando = _iDataAccess.CrearComando(spEditarRol);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@RolID", SqlDbType.Int) { Value = rol.RolID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = rol.Descripcion });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoRolAsync(int rolId, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoRol = "dbo.SpCambiarEstadoRol";

            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoRol);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@RolID", SqlDbType.Int) { Value = rolId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });

            await comando.ExecuteNonQueryAsync();
        }

        public async Task<List<Rol>> ListarRolesPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarRoles = "dbo.SpListarRolesPorEstado";
            List<Rol> listaRoles = [];

            using var dbComando = _iDataAccess.CrearComando(spListarRoles);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                listaRoles.Add(new Rol
                {
                    RolID = reader.GetInt32(reader.GetOrdinal("RolID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                });
            }

            return listaRoles;
        }
    }
}
