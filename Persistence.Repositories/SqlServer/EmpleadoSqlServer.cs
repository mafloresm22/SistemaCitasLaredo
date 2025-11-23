using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class EmpleadoSqlServer(IDataAccess iDataAccess) : IEmpleadoRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiEmpleadoExistePorNumeroDocumentoAsync(string numeroDocumento)
        {
            const string spVerificarEmpleadoExistente = "dbo.SpVerificarEmpleadoExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarEmpleadoExistente);
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = numeroDocumento });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
        public async Task<IEnumerable<Empleado>> BuscarEmpleadoAsync(int? empleadoId = null, string? numeroDocumento = null, int? empleadoCargoId = null, EstadoEmpleado? estado = null)
        {
            const string spBuscarEmpleado = "dbo.SpBuscarEmpleado";
            List<Empleado> empleados = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarEmpleado);
            comando.Parameters.Add(new SqlParameter("@EmpleadoID", SqlDbType.Int) { Value = (object?)empleadoId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = (object?)numeroDocumento ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@EmpleadoCargoID", SqlDbType.Int) { Value = (object?)empleadoCargoId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                empleados.Add(new Empleado
                {
                    EmpleadoID = reader.GetInt32(reader.GetOrdinal("EmpleadoID")),
                    Usuario = new Usuario
                    {
                        UsuarioID = reader.GetInt32(reader.GetOrdinal("UsuarioID"))
                    },
                    Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                    Materno = reader.GetString(reader.GetOrdinal("Materno")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                    Cargo = new Cargo
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Cargo")),

                    },
                    FechaNacimiento = reader.GetDateTime(reader.GetOrdinal("FechaNacimiento")),
                    TipoDocumento = new TipoDocumento
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("TipoDocumento"))
                    },
                    NumeroDocumento = reader.GetString(reader.GetOrdinal("NumeroDocumento")),
                    Sexo = reader.GetString(reader.GetOrdinal("Sexo"))[0],
                    Telefono = reader.GetString(reader.GetOrdinal("Telefono")),
                    Estado = (EstadoEmpleado)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return empleados;
        }
        public async Task<int> CrearEmpleadoAsync(Empleado empleado)
        {
            const string spCrearEmpleado = "dbo.SpCrearEmpleado";
            using var comando = (SqlCommand)_iDataAccess.CrearComando(spCrearEmpleado);
            comando.Parameters.Add(new SqlParameter("@EmpleadoUsuarioID", SqlDbType.Int) { Value = empleado.Usuario.UsuarioID });
            comando.Parameters.Add(new SqlParameter("@EmpleadoTipoDocumentoID", SqlDbType.Int) { Value = empleado.TipoDocumento.TipoDocumentoID });
            comando.Parameters.Add(new SqlParameter("@EmpleadoCargoID", SqlDbType.Int) { Value = empleado.Cargo.CargoID });
            comando.Parameters.Add(new SqlParameter("@Paterno", SqlDbType.NVarChar, 50) { Value = empleado.Paterno });
            comando.Parameters.Add(new SqlParameter("@Materno", SqlDbType.NVarChar, 50) { Value = empleado.Materno });
            comando.Parameters.Add(new SqlParameter("@Nombres", SqlDbType.NVarChar, 50) { Value = empleado.Nombres });
            comando.Parameters.Add(new SqlParameter("@FechaNacimiento", SqlDbType.Date) { Value = empleado.FechaNacimiento });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = empleado.NumeroDocumento });
            comando.Parameters.Add(new SqlParameter("@Sexo", SqlDbType.NChar) { Value = empleado.Sexo });
            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9) { Value = empleado.Telefono });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)empleado.Estado });

            var id = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(id);
        }
        public async Task EditarEmpleadoAsync(Empleado empleado)
        {
            const string spEditarEmpleado = "dbo.SpEditarEmpleado";
            using var comando = (SqlCommand)_iDataAccess.CrearComando(spEditarEmpleado);
            comando.Parameters.Add(new SqlParameter("@EmpleadoID", SqlDbType.Int) { Value = empleado.EmpleadoID });
            comando.Parameters.Add(new SqlParameter("@EmpleadoTipoDocumentoID", SqlDbType.Int) { Value = empleado.TipoDocumento.TipoDocumentoID });
            comando.Parameters.Add(new SqlParameter("@EmpleadoCargoID", SqlDbType.Int) { Value = empleado.Cargo.CargoID });
            comando.Parameters.Add(new SqlParameter("@Paterno", SqlDbType.NVarChar, 50) { Value = empleado.Paterno });
            comando.Parameters.Add(new SqlParameter("@Materno", SqlDbType.NVarChar, 50) { Value = empleado.Materno });
            comando.Parameters.Add(new SqlParameter("@Nombres", SqlDbType.NVarChar, 50) { Value = empleado.Nombres });
            comando.Parameters.Add(new SqlParameter("@FechaNacimiento", SqlDbType.Date) { Value = empleado.FechaNacimiento });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = empleado.NumeroDocumento });
            comando.Parameters.Add(new SqlParameter("@Sexo", SqlDbType.NChar) { Value = empleado.Sexo });
            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9) { Value = empleado.Telefono });
            await comando.ExecuteNonQueryAsync();

        }
        public async Task CambiarEstadoEmpleadoAsync(int empleadoId, EstadoEmpleado nuevoEstado)
        {
            const string SpCambiarEstadoEmpleado = "dbo.SpCambiarEstadoEmpleado";
            using var comando = (SqlCommand)_iDataAccess.CrearComando(SpCambiarEstadoEmpleado);
            comando.Parameters.Add(new SqlParameter("@EmpleadoID", SqlDbType.Int) { Value = empleadoId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });
            await comando.ExecuteNonQueryAsync();
        }
        public async Task<List<Empleado>> ListarEmpleadosPorEstadoAsync(EstadoEmpleado estado)
        {
            const string spBuscarEmpleado = "dbo.SpBuscarEmpleado";
            List<Empleado> empleados = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarEmpleado);
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                empleados.Add(new Empleado
                {
                    EmpleadoID = reader.GetInt32(reader.GetOrdinal("EmpleadoID")),
                    Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                    Materno = reader.GetString(reader.GetOrdinal("Materno")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                    Cargo = new Cargo
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Cargo")),

                    },
                    FechaNacimiento = reader.GetDateTime(reader.GetOrdinal("FechaNacimiento")),
                    TipoDocumento = new TipoDocumento
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("TipoDocumento"))
                    },
                    NumeroDocumento = reader.GetString(reader.GetOrdinal("NumeroDocumento")),
                    Sexo = reader.GetString(reader.GetOrdinal("Sexo"))[0],
                    Telefono = reader.GetString(reader.GetOrdinal("Telefono")),
                });
            }
            return empleados;
        }
    }
}
