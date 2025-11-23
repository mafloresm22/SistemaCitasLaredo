using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class ConstanteSqlServer(IDataAccess iDataAccess) : IConstanteRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiConstanteExisteAsync(string descripcion, string valor)
        {
            const string spName = "dbo.SpConstanteVerificarExistencia";

            // CLAVE: Conversión segura de string a INT, ya que la tabla SQL espera INT.
            if (!int.TryParse(valor, out int valorInt))
            {
                // Si el valor no es un entero válido, no puede coincidir con un Valor INT en la base de datos.
                return false;
            }

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = descripcion });
            sqlComando.Parameters.Add(new SqlParameter("@Valor", SqlDbType.Int) { Value = valorInt }); // Usamos el valor INT

            var resultado = await sqlComando.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<Constante>> BuscarConstanteAsync(int? constanteId = null, int? grupoId = null, string? valor = null, string? descripcion = null)
        {
            const string spName = "dbo.SpConstanteBuscar";
            List<Constante> constantes = [];

            // CLAVE: Conversión del parámetro string 'valor' a int? para el SP.
            int? valorInt = null;
            if (!string.IsNullOrEmpty(valor) && int.TryParse(valor, out int parsedValue))
            {
                valorInt = parsedValue;
            }

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@ConstanteID", SqlDbType.Int) { Value = (object?)constanteId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@GrupoID", SqlDbType.Int) { Value = (object?)grupoId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Valor", SqlDbType.Int) { Value = (object?)valorInt ?? DBNull.Value }); // Usamos el valor INT?
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                int ordGrupoID = reader.GetOrdinal("GrupoID");
                int ordValor = reader.GetOrdinal("Valor");
                int ordDescripcion = reader.GetOrdinal("Descripcion");
                int ordFechaRegistro = reader.GetOrdinal("FechaRegistro");

                // El SP debería devolver GrupoDescripcion si se usa un JOIN
                int? ordGrupoDescripcion = null;
                try { ordGrupoDescripcion = reader.GetOrdinal("GrupoDescripcion"); } catch { /* Ignorar si no está */ }

                constantes.Add(new Constante
                {
                    ConstanteID = reader.GetInt32(reader.GetOrdinal("ConstanteID")),

                    // GrupoID es INT NOT NULL en la entidad, pero el campo en SQL es FK.
                    Grupo = new Grupo
                    {
                        GrupoID = reader.IsDBNull(ordGrupoID) ? 0 : reader.GetInt32(ordGrupoID),
                        Descripcion = (ordGrupoDescripcion.HasValue && !reader.IsDBNull(ordGrupoDescripcion.Value))
                                    ? reader.GetString(ordGrupoDescripcion.Value)
                                    : string.Empty
                    },

                    // Valor es INT NOT NULL en SQL, por lo que GetInt32 es seguro.
                    Valor = reader.GetInt32(ordValor),

                    Descripcion = reader.GetString(ordDescripcion),
                    FechaRegistro = reader.GetDateTime(ordFechaRegistro)
                });
            }
            return constantes;
        }

        public async Task<int> CrearConstanteAsync(Constante constante)
        {
            const string spName = "dbo.SpConstanteCrear";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            // Asumimos que la entidad Constante tiene las propiedades necesarias
            sqlComando.Parameters.Add(new SqlParameter("@GrupoID", SqlDbType.Int) { Value = constante.Grupo.GrupoID });
            sqlComando.Parameters.Add(new SqlParameter("@Valor", SqlDbType.Int) { Value = constante.Valor }); // Valor es INT en la entidad
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = constante.Descripcion });

            var idConstante = await sqlComando.ExecuteScalarAsync();

            return Convert.ToInt32(idConstante);
        }

        public async Task EditarConstanteAsync(Constante constante)
        {
            const string spName = "dbo.SpConstanteEditar";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@ConstanteID", SqlDbType.Int) { Value = constante.ConstanteID });
            sqlComando.Parameters.Add(new SqlParameter("@GrupoID", SqlDbType.Int) { Value = constante.Grupo.GrupoID });
            sqlComando.Parameters.Add(new SqlParameter("@Valor", SqlDbType.Int) { Value = constante.Valor });
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = constante.Descripcion });

            await sqlComando.ExecuteNonQueryAsync();
        }
    }
}
