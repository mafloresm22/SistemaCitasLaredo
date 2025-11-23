using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class TipoFamiliarSqlServer (IDataAccess iDataAccess) : ITipoFamiliarRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarExistenciaTipoFamiliarAsync(string descripcion)
        {
            const string spVerificarExistenciaTipoFamiliarAsync = "SpVerificarTipoFamiliarExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarExistenciaTipoFamiliarAsync);
            comando.Parameters.Add(new SqlParameter("@Descripcion", System.Data.SqlDbType.NVarChar, 150) { Value = descripcion });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
        public async Task<IEnumerable<TipoFamiliar>> BuscarAsync(int? tipoFamiliarId = null, string? descripcion = null, int? estado = null)
        {
            const string spBuscarTipoFamiliar = "SpBuscarTipoFamiliar";
            var tipoFamiliar = new List<TipoFamiliar>();

            using var comando = _iDataAccess.CrearComando(spBuscarTipoFamiliar);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            comando.Parameters.Add(new SqlParameter("@TipoFamiliarID", System.Data.SqlDbType.Int)
            {
                Value = (object?)tipoFamiliarId ?? DBNull.Value
            });
            comando.Parameters.Add(new SqlParameter("@Descripcion", System.Data.SqlDbType.NVarChar, 50)
            {
                Value = (object?)descripcion ?? DBNull.Value
            });
            comando.Parameters.Add(new SqlParameter("@Estado", System.Data.SqlDbType.Int)
            {
                Value = (object?)estado ?? DBNull.Value
            });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tipoFamiliar.Add(new TipoFamiliar
                {
                    TipoFamiliarID = reader.GetInt32(reader.GetOrdinal("TipoFamiliarID")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("Descripcion")),
                                Estado = reader.IsDBNull(reader.GetOrdinal("Estado"))
                    ? EstadoGeneral.Activo 
                    : (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });

            }

            return tipoFamiliar;
        }

        public async Task<int> CrearAsync(TipoFamiliar tipoFamiliar)
        {
            const string spCrear = "SpCrearTipoFamiliar";

            using var comando = _iDataAccess.CrearComando(spCrear);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            comando.Parameters.Add(new SqlParameter("@Descripcion", System.Data.SqlDbType.NVarChar, 50)
            {
                Value = tipoFamiliar.Descripcion
            });
            comando.Parameters.Add(new SqlParameter("@Estado", System.Data.SqlDbType.Int)
            {
                Value = (int)tipoFamiliar.Estado
            });

            try
            {
                // Ejecuta y retorna el ID del nuevo registro
                var result = await comando.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (SqlException ex)
            {
                // Manejo de errores, p. ej., duplicado
                throw new Exception($"Error al crear TipoFamiliar: {ex.Message}", ex);
            }
        }

        public async Task<bool> EditarAsync(TipoFamiliar tipoFamiliar)
        {
            const string spEditar = "SpEditarTipoFamiliar";

            using var comando = _iDataAccess.CrearComando(spEditar);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            comando.Parameters.Add(new SqlParameter("@TipoFamiliarID", System.Data.SqlDbType.Int)
            {
                Value = tipoFamiliar.TipoFamiliarID
            });
            comando.Parameters.Add(new SqlParameter("@Descripcion", System.Data.SqlDbType.NVarChar, 50)
            {
                Value = tipoFamiliar.Descripcion
            });
            comando.Parameters.Add(new SqlParameter("@Estado", System.Data.SqlDbType.Int)
            {
                Value = (int)tipoFamiliar.Estado
            });

            try
            {
                var filasAfectadas = await comando.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
            catch (SqlException ex)
            {
                // Manejo de errores, p. ej., duplicado o registro no existente
                throw new Exception($"Error al editar TipoFamiliar: {ex.Message}", ex);
            }
        }

        public async Task<bool> CambiarEstadoTipoFamiliarAsync(int tipoFamiliarId, EstadoGeneral estado)
        {
            const string spCambiarEstado = "SpCambiarEstadoTipoFamiliar";

            using var comando = _iDataAccess.CrearComando(spCambiarEstado);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new SqlParameter("@TipoFamiliarID", SqlDbType.Int)
            {
                Value = tipoFamiliarId
            });

            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int)
            {
                Value = (int)estado
            });

            try
            {
                var filas = await comando.ExecuteNonQueryAsync();
                return filas > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al cambiar el estado del TipoFamiliar: {ex.Message}", ex);
            }
        }

    }
}
