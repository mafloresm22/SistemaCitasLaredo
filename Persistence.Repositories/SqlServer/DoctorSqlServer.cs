using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;
using static Layer.Domain.Entities.Doctor;

namespace Persistence.Repositories.SqlServer
{
    public class DoctorSqlServer(IDataAccess iDataAccess) : IDoctorRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        public async Task<bool> VerificarSiDoctorExistePorNumeroDocumentoAsync(string numeroDocumento)
        {
            const string spVerificarDoctorExistente = "dbo.SpVerificarDoctorExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarDoctorExistente);
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = numeroDocumento });
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
        public async Task<IEnumerable<Doctor>> BuscarDoctorAsync(int? doctorId = null, int? doctorEspecialidadId = null, int? doctorTipoContratoId = null, string? numeroDocumento = null, EstadoDoctor? estado = null)
        {
            const string spBuscarDoctor = "dbo.SpBuscarDoctor";
            List<Doctor> doctores = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarDoctor);
            comando.Parameters.Add(new SqlParameter("@DoctorID", SqlDbType.Int) { Value = (object?)doctorId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@DoctorEspecialidadID", SqlDbType.Int) { Value = (object?)doctorEspecialidadId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@DoctorTipoContratoID", SqlDbType.Int) { Value = (object?)doctorTipoContratoId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = (object?)numeroDocumento ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                doctores.Add(new Doctor
                {
                    DoctorID = reader.GetInt32(reader.GetOrdinal("DoctorID")),
                    Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                    Materno = reader.GetString(reader.GetOrdinal("Materno")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                    Especialidad = new Especialidad
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Especialidad"))
                    },
                    TipoContrato = new TipoContrato
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("TipoContrato"))
                    },
                    NumeroDocumento = reader.GetString(reader.GetOrdinal("NumeroDocumento")),
                    Sexo = reader.GetString(reader.GetOrdinal("Sexo"))[0],
                    Telefono = reader.GetString(reader.GetOrdinal("Telefono")),
                    Estado = (EstadoDoctor)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return doctores;
        }

        public async Task<int> CrearDoctorAsync(Doctor doctor)
        {
            const string spCrearDoctor = "dbo.SpCrearDoctor";
            using var dbComando = _iDataAccess.CrearComando(spCrearDoctor);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@DoctorUsuarioID", SqlDbType.Int) { Value = doctor.Usuario.UsuarioID });
            comando.Parameters.Add(new SqlParameter("@DoctorEspecialidadID", SqlDbType.Int) { Value = doctor.Especialidad.EspecialidadID });
            comando.Parameters.Add(new SqlParameter("@DoctorTipoDocumentoID", SqlDbType.Int) { Value = doctor.TipoDocumento.TipoDocumentoID });
            comando.Parameters.Add(new SqlParameter("@DoctorTipoContratoID", SqlDbType.Int) { Value = doctor.TipoContrato.TipoContratoID });
            comando.Parameters.Add(new SqlParameter("@Paterno", SqlDbType.NVarChar, 50) { Value = doctor.Paterno });
            comando.Parameters.Add(new SqlParameter("@Materno", SqlDbType.NVarChar, 50) { Value = doctor.Materno });
            comando.Parameters.Add(new SqlParameter("@Nombres", SqlDbType.NVarChar, 50) { Value = doctor.Nombres });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = doctor.NumeroDocumento });
            comando.Parameters.Add(new SqlParameter("@Sexo", SqlDbType.NChar, 1) { Value = doctor.Sexo });
            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9) { Value = doctor.Telefono });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)doctor.Estado });
            var doctorId = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(doctorId);
        }

        public async Task EditarDoctorAsync(Doctor doctor)
        {
            const string spEditarDoctor = "dbo.SpEditarDoctor";
            using var dbComando = _iDataAccess.CrearComando(spEditarDoctor);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@DoctorID", SqlDbType.Int) { Value = doctor.DoctorID });
            comando.Parameters.Add(new SqlParameter("@DoctorEspecialidadID", SqlDbType.Int) { Value = doctor.Especialidad.EspecialidadID });
            comando.Parameters.Add(new SqlParameter("@DoctorTipoDocumentoID", SqlDbType.Int) { Value = doctor.TipoDocumento.TipoDocumentoID });
            comando.Parameters.Add(new SqlParameter("@DoctorTipoContratoID", SqlDbType.Int) { Value = doctor.TipoContrato.TipoContratoID });
            comando.Parameters.Add(new SqlParameter("@Paterno", SqlDbType.NVarChar, 50) { Value = doctor.Paterno });
            comando.Parameters.Add(new SqlParameter("@Materno", SqlDbType.NVarChar, 50) { Value = doctor.Materno });
            comando.Parameters.Add(new SqlParameter("@Nombres", SqlDbType.NVarChar, 50) { Value = doctor.Nombres });
            comando.Parameters.Add(new SqlParameter("@NumeroDocumento", SqlDbType.NVarChar, 20) { Value = doctor.NumeroDocumento });
            comando.Parameters.Add(new SqlParameter("@Sexo", SqlDbType.NChar, 1) { Value = doctor.Sexo });
            comando.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NChar, 9) { Value = doctor.Telefono });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoDoctorAsync(int doctorId, EstadoDoctor nuevoEstado)
        {
            const string spCambiarEstadoDoctor = "dbo.SpCambiarEstadoDoctor";
            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoDoctor);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@DoctorID", SqlDbType.Int) { Value = doctorId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task<List<Doctor>> ListarDoctoresPorEstadoAsync(EstadoDoctor estado)
        {
            const string spListarDoctoresPorEstado = "dbo.SpListarDoctoresPorEstado";
            List<Doctor> doctores = [];

            using var dbComando = _iDataAccess.CrearComando(spListarDoctoresPorEstado);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                doctores.Add(new Doctor
                {
                    DoctorID = reader.GetInt32(reader.GetOrdinal("DoctorID")),
                    Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                    Materno = reader.GetString(reader.GetOrdinal("Materno")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                    Especialidad = new Especialidad
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Especialidad"))
                    },
                    TipoContrato = new TipoContrato
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("TipoContrato"))
                    },
                    NumeroDocumento = reader.GetString(reader.GetOrdinal("NumeroDocumento")),

                    // CLAVE: Usar .Trim() para eliminar el relleno de espacios en NCHAR
                    Sexo = reader.GetString(reader.GetOrdinal("Sexo")).Trim()[0],

                    // CLAVE: Usar .Trim() en Telefono
                    Telefono = reader.GetString(reader.GetOrdinal("Telefono")).Trim(),

                    // Nota: Se asume que el campo Estado no se mapea, ya que no está en el DTO de listado.
                });
            }
            return doctores;
        }

        public async Task<List<Doctor>> ListarDoctoresPorEspecialidad(int especialidadId)
        {
            const string spListarDoctoresPorEspecialidad = "dbo.SpListarDoctoresPorEspecialidad";
            List<Doctor> doctores = [];

            using var dbComando = _iDataAccess.CrearComando(spListarDoctoresPorEspecialidad);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@Especialidad", SqlDbType.Int) { Value = especialidadId });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                doctores.Add(new Doctor
                {
                    DoctorID = reader.GetInt32(reader.GetOrdinal("DoctorID")),
                    Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                    Materno = reader.GetString(reader.GetOrdinal("Materno")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                });
            }
            return doctores;
        }

        public async Task<IEnumerable<DoctorBusquedaPorNombre>> BuscarDoctorPorNombreAsync(string doctorNombre)
        {
            const string spBuscarDoctorPorNombre = "dbo.SpBuscarDoctorNombre";
            List<DoctorBusquedaPorNombre> doctores = [];

            using var dbComando = _iDataAccess.CrearComando(spBuscarDoctorPorNombre);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@DoctorBusqueda", SqlDbType.NVarChar, 100) { Value = doctorNombre });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                doctores.Add(new DoctorBusquedaPorNombre
                {
                    DoctorID = reader.GetInt32(reader.GetOrdinal("DoctorID")),
                    NombreCompleto = reader.GetString(reader.GetOrdinal("Doctor"))
                });
            }
            return doctores;
        }
    }
}
