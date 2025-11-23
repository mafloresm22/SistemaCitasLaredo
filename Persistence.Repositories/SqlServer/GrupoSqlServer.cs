using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;


namespace Persistence.Repositories.SqlServer
{
    public class GrupoSqlServer(IDataAccess iDataAccess) : IGrupoRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiGrupoExisteAsync(string descripcion)
        {
            const string spName = "dbo.SpGrupoVerificarExistencia";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            // Usamos NVARCHAR(150) que es el tamaño de la columna Descripcion en la tabla Grupo
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = descripcion });

            // El SP devuelve 0 o 1
            var resultado = await sqlComando.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }
        public async Task<IEnumerable<Grupo>> BuscarGrupoAsync(int? grupoId, string? descripcion = null)
        {
            const string spName = "dbo.SpGrupoBuscar";
            List<Grupo> grupos = [];

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@GrupoID", SqlDbType.Int) { Value = (object?)grupoId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                // Mapeo simple de los datos devueltos
                grupos.Add(new Grupo
                {
                    GrupoID = reader.GetInt32(reader.GetOrdinal("GrupoID")),
                    // Descripcion es NOT NULL según el SP que la inserta, pero si no fuera NOT NULL debería usarse IsDBNull
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro"))
                });
            }
            return grupos;
        }
        public async Task<int> CrearGrupoAsync(Grupo grupo)
        {
            const string spName = "dbo.SpGrupoCrear";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = grupo.Descripcion });

            // El SP devuelve el ID insertado por SCOPE_IDENTITY()
            var idGrupo = await sqlComando.ExecuteScalarAsync();

            return Convert.ToInt32(idGrupo);
        }
        public async Task EditarGrupoAsync(Grupo grupo)
        {
            const string spName = "dbo.SpGrupoEditar";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@GrupoID", SqlDbType.Int) { Value = grupo.GrupoID });
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = grupo.Descripcion });

            await sqlComando.ExecuteNonQueryAsync();
        }
    }
}