using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;

namespace Persistence.Repositories.SqlServer
{
    public class UsuarioSqlServer(IDataAccess iDataAccess) : IUsuarioRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiUsuarioExistePorNombreAsync(string nombreUsuario)
        {
            const string spVerificarUsuarioExistente = "dbo.SpVerificarUsuarioExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarUsuarioExistente);
            comando.Parameters.Add(new SqlParameter("@UsuarioNombre", SqlDbType.NVarChar, 150) { Value = nombreUsuario });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        // En SistemaCitasLaredo/Persistence.Repositories/SqlServer/UsuarioSqlServer.cs

        public async Task<IEnumerable<Usuario>> BuscarUsuariosAsync(int? usuarioId = null, string? nombreUsuario = null, EstadoGeneral? estado = null)
        {
            const string spBuscarUsuario = "dbo.SpBuscarUsuario";
            List<Usuario> usuarios = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarUsuario);
            comando.Parameters.Add(new SqlParameter("@UsuarioID", SqlDbType.Int) { Value = (object?)usuarioId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@UsuarioNombre", SqlDbType.NVarChar, 150) { Value = (object?)nombreUsuario ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                usuarios.Add(new Usuario
                {
                    UsuarioID = reader.GetInt32(reader.GetOrdinal("UsuarioID")),
                    PasswordHash = (byte[])reader["PasswordHash"],
                    PasswordSalt = (byte[])reader["PasswordSalt"],

                    UsuarioNombre = reader.GetString(reader.GetOrdinal("UsuarioNombre")),
                    Rol = new Rol
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Rol"))
                    },
                    Correo = reader.GetString(reader.GetOrdinal("Correo")),
                    FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro")).Date,
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }

            return usuarios;
        }

        public async Task<int> CrearUsuarioAsync(Usuario usuario)
        {
            const string spCrearUsuario = "dbo.SpCrearUsuario";
            using var comando = (SqlCommand)_iDataAccess.CrearComando(spCrearUsuario);
            comando.Parameters.Add(new SqlParameter("@UsuarioRolID", SqlDbType.Int) { Value = usuario.Rol.RolID });
            comando.Parameters.Add(new SqlParameter("@UsuarioNombre", SqlDbType.NVarChar, 150) { Value = usuario.UsuarioNombre });
            comando.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.VarBinary, 255) { Value = usuario.PasswordHash });
            comando.Parameters.Add(new SqlParameter("@PasswordSalt", SqlDbType.VarBinary, 255) { Value = usuario.PasswordSalt });
            comando.Parameters.Add(new SqlParameter("@Correo", SqlDbType.NVarChar, 150) { Value = usuario.Correo });
            comando.Parameters.Add(new SqlParameter("@FechaRegistro", SqlDbType.Date) { Value = usuario.FechaRegistro });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)usuario.Estado });

            var id = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(id);
        }

        public async Task EditarUsuarioAsync(Usuario usuario)
        {
            const string spEditarUsuario = "dbo.SpEditarUsuario";
            using var comando = (SqlCommand)_iDataAccess.CrearComando(spEditarUsuario);
            comando.Parameters.Add(new SqlParameter("@UsuarioID", SqlDbType.Int) { Value = usuario.UsuarioID });
            comando.Parameters.Add(new SqlParameter("@UsuarioRolID", SqlDbType.Int) { Value = usuario.Rol.RolID });
            comando.Parameters.Add(new SqlParameter("@UsuarioNombre", SqlDbType.NVarChar, 150) { Value = usuario.UsuarioNombre });
            comando.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.VarBinary, 255) { Value = usuario.PasswordHash });
            comando.Parameters.Add(new SqlParameter("@PasswordSalt", SqlDbType.VarBinary, 255) { Value = usuario.PasswordSalt });
            comando.Parameters.Add(new SqlParameter("@Correo", SqlDbType.NVarChar, 150) { Value = usuario.Correo });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoUsuarioAsync(int usuarioId, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoUsuario = "dbo.SpCambiarEstadoUsuario";
            using var comando = (SqlCommand)_iDataAccess.CrearComando(spCambiarEstadoUsuario);
            comando.Parameters.Add(new SqlParameter("@UsuarioID", SqlDbType.Int) { Value = usuarioId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task<List<Usuario>> ListarUsuariosPorEstadoAsync(EstadoGeneral estado)
        {
            const string spListarUsuariosPorEstado = "dbo.SpListarUsuariosPorEstado";
            List<Usuario> usuarios = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spListarUsuariosPorEstado);
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                usuarios.Add(new Usuario
                {
                    UsuarioID = reader.GetInt32(reader.GetOrdinal("UsuarioID")),
                    UsuarioNombre = reader.GetString(reader.GetOrdinal("UsuarioNombre")),
                    Rol = new Rol
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Rol"))
                    },
                    Correo = reader.GetString(reader.GetOrdinal("Correo")),
                    FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro")).Date,
                });
            }
            return usuarios;
        }
        public async Task<Usuario?> ObtenerUsuarioParaLoginAsync(string usuarioNombre)
        {
            const string spName = "dbo.SpUsuarioLogin";

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spName);

            comando.Parameters.Add(new SqlParameter("@UsuarioNombre", SqlDbType.NVarChar, 150) { Value = usuarioNombre });

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                // Mapeo simple de los datos devueltos
                return new Usuario
                {
                    UsuarioID = reader.GetInt32(reader.GetOrdinal("UsuarioID")),
                    UsuarioNombre = reader.GetString(reader.GetOrdinal("UsuarioNombre")),
                    PasswordHash = (byte[])reader["PasswordHash"],
                    PasswordSalt = (byte[])reader["PasswordSalt"],
                    Rol = new Rol { RolID = reader.GetInt32(reader.GetOrdinal("UsuarioRolID")) },
                    Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                };
            }
            return null;
        }

        public async Task<Paciente?> ObtenerUsuarioPacienteParaLoginAsync(string usuarioNombre)
        {
            const string spName = "dbo.SpUsuarioLoginPaciente";

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spName);

            comando.Parameters.Add(new SqlParameter("@UsuarioNombre", SqlDbType.NVarChar, 150) { Value = usuarioNombre });

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                // Mapeo simple de los datos devueltos
                return new Paciente
                {
                    Usuario = new Usuario
                    {
                        UsuarioID = reader.GetInt32(reader.GetOrdinal("PacienteUsuarioID")),
                        PasswordHash = (byte[])reader["PasswordHash"],
                        PasswordSalt = (byte[])reader["PasswordSalt"],
                        Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado"))
                    },
                    PacienteID = reader.GetInt32(reader.GetOrdinal("PacienteID"))
                };
            }
            return null;
        }
    }
}
