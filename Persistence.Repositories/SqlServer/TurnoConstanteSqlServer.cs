using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class TurnoConstanteSqlServer(IDataAccess iDataAccess) : ITurnoConstanteRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;
        public async Task<bool> VerificarSiTurnoConstanteExisteAsync(string descripcion, string valor)
        {
            const string spName = "dbo.SpVerificarExistenciaTurnoConstante";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            // Los SPs de verificación generalmente usan NVARCHAR(150) y NVARCHAR(5)
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = descripcion });
            sqlComando.Parameters.Add(new SqlParameter("@Valor", SqlDbType.NVarChar, 5) { Value = valor });

            var resultado = await sqlComando.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<TurnoConstante>> BuscarTurnoConstanteAsync(int? turnoConstanteId = null, int? grupoId = null, string? valor = null, string? descripcion = null, string? turno = null)
        {
            const string spName = "dbo.SpBuscarTurnoConstante";
            List<TurnoConstante> turnosConstantes = [];

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@TurnoConstanteID", SqlDbType.Int) { Value = (object?)turnoConstanteId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@GrupoID", SqlDbType.Int) { Value = (object?)grupoId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Valor", SqlDbType.NVarChar, 5) { Value = (object?)valor ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Turno", SqlDbType.NVarChar, 15) { Value = (object?)turno ?? DBNull.Value });


            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                // Obtener ordinales de antemano para un mapeo más seguro y limpio
                int ordGrupoID = reader.GetOrdinal("GrupoID");
                int ordValor = reader.GetOrdinal("Valor");
                int ordDescripcion = reader.GetOrdinal("Descripcion");
                int ordTurno = reader.GetOrdinal("Turno");

                turnosConstantes.Add(new TurnoConstante
                {
                    TurnoConstanteID = reader.GetInt32(reader.GetOrdinal("TurnoConstanteID")),

                    // Manejo de GrupoID (INT, posible NULL en DB)
                    Grupo = new Grupo
                    {
                        GrupoID = reader.IsDBNull(ordGrupoID) ? 0 : reader.GetInt32(ordGrupoID)
                        // Si el SP devuelve GrupoDescripcion, se mapea aquí: Descripcion = reader.GetString(reader.GetOrdinal("GrupoDescripcion"))
                    },

                    // Manejo de Valor (NVARCHAR, posible NULL en DB)
                    Valor = reader.IsDBNull(ordValor) ? string.Empty : reader.GetString(ordValor),

                    // Manejo de Descripcion (NVARCHAR, posible NULL en DB)
                    Descripcion = reader.IsDBNull(ordDescripcion) ? string.Empty : reader.GetString(ordDescripcion),
                    Turno = reader.IsDBNull(ordTurno) ? string.Empty : reader.GetString(ordTurno),

                    // FechaRegistro es NOT NULL en DB
                    FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro"))
                });
            }
            return turnosConstantes;
        }

        public async Task<int> CrearTurnoConstanteAsync(TurnoConstante turnoConstante)
        {
            const string spName = "dbo.SpCrearTurnoConstante";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            // Se asume que la entidad TurnoConstante expone Grupo.GrupoID o GrupoID directamente
            sqlComando.Parameters.Add(new SqlParameter("@GrupoID", SqlDbType.Int) { Value = turnoConstante.Grupo.GrupoID });
            sqlComando.Parameters.Add(new SqlParameter("@Valor", SqlDbType.NVarChar, 5) { Value = turnoConstante.Valor });
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = turnoConstante.Descripcion });
            sqlComando.Parameters.Add(new SqlParameter("@Turno", SqlDbType.NVarChar, 15) { Value = turnoConstante.Turno });


            // ExecuteScalarAsync devuelve el ID insertado por SCOPE_IDENTITY()
            var idTurnoConstante = await sqlComando.ExecuteScalarAsync();

            return Convert.ToInt32(idTurnoConstante);
        }

        public async Task EditarTurnoConstanteAsync(TurnoConstante turnoConstante)
        {
            const string spName = "dbo.SpEditarTurnoConstante";

            using var comando = _iDataAccess.CrearComando(spName);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@TurnoConstanteID", SqlDbType.Int) { Value = turnoConstante.TurnoConstanteID });
            sqlComando.Parameters.Add(new SqlParameter("@GrupoID", SqlDbType.Int) { Value = turnoConstante.Grupo.GrupoID });
            sqlComando.Parameters.Add(new SqlParameter("@Valor", SqlDbType.NVarChar, 5) { Value = turnoConstante.Valor });
            sqlComando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = turnoConstante.Descripcion });
            sqlComando.Parameters.Add(new SqlParameter("@Turno", SqlDbType.NVarChar, 15) { Value = turnoConstante.Turno });


            await sqlComando.ExecuteNonQueryAsync();
        }

        public async Task<List<TurnoConstante>> ListarTurnoConstante()
        {
            // Reutilizamos el método BuscarTurnoConstanteAsync sin pasar filtros
            var turnosConstantes = await BuscarTurnoConstanteAsync();

            // El método de la interfaz requiere List<TurnoConstante>
            return turnosConstantes.ToList();
        }
    }
}
