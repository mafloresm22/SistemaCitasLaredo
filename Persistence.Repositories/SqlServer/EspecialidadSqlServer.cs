using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class EspecialidadSqlServer(IDataAccess iDataAccess) : IEspecialidadRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiEspecialidadExistePorDescripcionAsync(string nombreEspecialidad)
        {
            const string spVerificarEspecialidadExistente = "dbo.SpVerificarEspecialidadExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarEspecialidadExistente);
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = nombreEspecialidad });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<IEnumerable<Especialidad>> BuscarEspecialidadAsync(int? especialidadId = null, int? servicioId = null, string? descripcion = null, EstadoGeneral? estado = null)
        {
            const string spBuscarEspecialidad = "dbo.SpBuscarEspecialidad";
            List<Especialidad> especialidades = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarEspecialidad);
            comando.Parameters.Add(new SqlParameter("@EspecialidadID", SqlDbType.Int) { Value = (object?)especialidadId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@EspecialidadServicioID", SqlDbType.Int) { Value = (object?)servicioId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = (object?)descripcion ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                especialidades.Add(new Especialidad
                {
                    EspecialidadID = reader.GetInt32(reader.GetOrdinal("EspecialidadID")),
                    Servicio = new Servicio
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Servicio"))
                    },
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    LimiteCitasDiarias = reader.GetInt32(reader.GetOrdinal("LimiteCitasDiarias")),
                    MontoEspecialidad = reader.GetDecimal(reader.GetOrdinal("MontoEspecialidad")),
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return especialidades;
        }


        public async Task<int> CrearEspecialidadAsync(Especialidad especialidad)
        {
            const string spCrearEspecialidad = "dbo.SpCrearEspecialidad";
            using var dbComando = _iDataAccess.CrearComando(spCrearEspecialidad);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@EspecialidadServicioID", SqlDbType.Int) { Value = especialidad.Servicio.ServicioID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = especialidad.Descripcion });
            comando.Parameters.Add(new SqlParameter("@LimiteCitasDiarias", SqlDbType.Int) { Value = especialidad.LimiteCitasDiarias });
            comando.Parameters.Add(new SqlParameter("@MontoEspecialidad", SqlDbType.Decimal) { Value = especialidad.MontoEspecialidad });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)especialidad.Estado });
            var idEspecialidad = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(idEspecialidad);
        }

        public async Task EditarEspecialidadAsync(Especialidad especialidad)
        {
            const string spEditarEspecialidad = "dbo.SpEditarEspecialidad";
            using var dbComando = _iDataAccess.CrearComando(spEditarEspecialidad);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@EspecialidadID", SqlDbType.Int) { Value = especialidad.EspecialidadID });
            comando.Parameters.Add(new SqlParameter("@EspecialidadServicioID", SqlDbType.Int) { Value = especialidad.Servicio.ServicioID });
            comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 150) { Value = especialidad.Descripcion });
            comando.Parameters.Add(new SqlParameter("@LimiteCitasDiarias", SqlDbType.Int) { Value = especialidad.LimiteCitasDiarias });
            comando.Parameters.Add(new SqlParameter("@MontoEspecialidad", SqlDbType.Decimal) { Value = especialidad.MontoEspecialidad });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoEspecialidadAsync(int especialidadId, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoEspecialidad = "dbo.SpCambiarEstadoEspecialidad";
            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoEspecialidad);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@EspecialidadID", SqlDbType.Int) { Value = especialidadId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });
            await comando.ExecuteNonQueryAsync();
        }
        public async Task<List<Especialidad>> ListarEspecialidadesPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarEspecialidadesPorEstado = "dbo.SpListarEspecialidadesPorEstado";
            List<Especialidad> especialidades = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spListarEspecialidadesPorEstado);
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                especialidades.Add(new Especialidad
                {
                    EspecialidadID = reader.GetInt32(reader.GetOrdinal("EspecialidadID")),
                    Servicio = new Servicio
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Servicio"))
                    },
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                    LimiteCitasDiarias = reader.GetInt32(reader.GetOrdinal("LimiteCitasDiarias")),
                    MontoEspecialidad = reader.GetDecimal(reader.GetOrdinal("MontoEspecialidad")),
                });
            }
            return especialidades;
        }

        public async Task<List<Especialidad>> ListarEspecialidadesPorNombreAsync()
        {
            const string spListarEspecialidadesPorNombre = "dbo.SpListarEspecialidadesPorNombre";
            List<Especialidad> especialidades = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spListarEspecialidadesPorNombre);

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                especialidades.Add(new Especialidad
                {
                    EspecialidadID = reader.GetInt32(reader.GetOrdinal("EspecialidadID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                });
            }
            return especialidades;
        }
    }
}
