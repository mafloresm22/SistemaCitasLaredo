using Layer.Domain.Entities;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;
using static Layer.Domain.Entities.Horario;

namespace Persistence.Repositories.SqlServer
{
    // Asumo que IHorarioRepositorio es la interfaz IHorarioRepository previamente definida.
    public class HorarioSqlServer(IDataAccess iDataAccess) : IHorarioRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        // --- 1. Verificar Traslape ---
        // Se asume que el SP dbo.SpVerificarHorarioExistente usa @Fecha, no @HorarioCalendarioID
        public async Task<bool> VerificarTraslapeAsync(int horarioDoctor, DateTime fecha, int turnoConstante, TimeSpan horaInicio, TimeSpan horaFin, int? horarioId = null)
        {
            const string spVerificarHorarioExistente = "dbo.SpVerificarHorarioExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarHorarioExistente);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@HorarioDoctorID", SqlDbType.Int) { Value = horarioDoctor });
            // Se usa @Fecha (DATE) en lugar de @HorarioCalendarioID (INT) para coincidir con el SP
            sqlComando.Parameters.Add(new SqlParameter("@Fecha", SqlDbType.Date) { Value = fecha });
            sqlComando.Parameters.Add(new SqlParameter("@HorarioTurnoConstanteID", SqlDbType.Int) { Value = turnoConstante });
            sqlComando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = horaInicio });
            sqlComando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = horaFin });
            // Parámetro opcional para la exclusión en edición
            sqlComando.Parameters.Add(new SqlParameter("@HorarioID", SqlDbType.Int) { Value = (object?)horarioId ?? DBNull.Value });

            var resultado = await sqlComando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        // --- 2. Buscar Horarios ---
        public async Task<IEnumerable<Horario>> BuscarHorarioAsync(int? horarioId = null, int? turnoConstanteId = null, string? doctorNombreCompleto = null, DateTime? fecha = null)
        {
            const string spBuscarHorario = "dbo.SpBuscarHorario";
            List<Horario> horarios = [];

            using var comando = _iDataAccess.CrearComando(spBuscarHorario);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@HorarioID", SqlDbType.Int) { Value = (object?)horarioId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@HorarioTurnoConstanteID", SqlDbType.Int) { Value = (object?)turnoConstanteId ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@DoctorNombreCompleto", SqlDbType.NVarChar, 255) { Value = (object?)doctorNombreCompleto ?? DBNull.Value });
            // El SP usa @Fecha para filtrar
            sqlComando.Parameters.Add(new SqlParameter("@Fecha", SqlDbType.Date) { Value = (object?)fecha ?? DBNull.Value });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                horarios.Add(MapearHorario(reader));
            }

            return horarios;
        }

        // --- 3. Crear Horario ---
        public async Task<int> CrearHorarioAsync(Horario horario)
        {
            const string spCrearHorario = "dbo.SpCrearHorario";
            using var dbComando = _iDataAccess.CrearComando(spCrearHorario);
            var comando = (SqlCommand)dbComando;

            // Se usa la Fecha del objeto Horario, que se mapea a la columna Fecha en la tabla Horario
            comando.Parameters.Add(new SqlParameter("@Fecha", SqlDbType.Date) { Value = horario.Fecha });
            comando.Parameters.Add(new SqlParameter("@HorarioDoctorID", SqlDbType.Int) { Value = horario.Doctor.DoctorID });
            comando.Parameters.Add(new SqlParameter("@HorarioTurnoConstanteID", SqlDbType.Int) { Value = horario.TurnoConstante.TurnoConstanteID });
            comando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = horario.HoraInicio });
            comando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = horario.HoraFin });

            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado);
        }

        // --- 4. Editar Horario ---
        public async Task EditarHorarioAsync(Horario horario)
        {
            const string spEditarHorario = "dbo.SpEditarHorario";
            using var dbComando = _iDataAccess.CrearComando(spEditarHorario);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@HorarioID", SqlDbType.Int) { Value = horario.HorarioID });
            // Se usa la Fecha del objeto Horario
            comando.Parameters.Add(new SqlParameter("@Fecha", SqlDbType.Date) { Value = horario.Fecha });
            comando.Parameters.Add(new SqlParameter("@HorarioDoctorID", SqlDbType.Int) { Value = horario.Doctor.DoctorID });
            comando.Parameters.Add(new SqlParameter("@HorarioTurnoConstanteID", SqlDbType.Int) { Value = horario.TurnoConstante.TurnoConstanteID });
            comando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = horario.HoraInicio });
            comando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = horario.HoraFin });

            await comando.ExecuteNonQueryAsync();
        }

        // --- 5. Listar Horarios ---
        public async Task<IEnumerable<Horario>> ListarHorariosAsync()
        {
            const string spListarHorarios = "dbo.SpListarHorarios";
            List<Horario> horarios = [];

            using var dbComando = _iDataAccess.CrearComando(spListarHorarios);
            var comando = (SqlCommand)dbComando;

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                horarios.Add(MapearHorario(reader));
            }
            return horarios;
        }

        private static Horario MapearHorario(SqlDataReader reader)
        {
            return new Horario
            {
                HorarioID = reader.GetInt32(reader.GetOrdinal("HorarioID")),
                HoraInicio = reader.GetTimeSpan(reader.GetOrdinal("HoraInicio")),
                HoraFin = reader.GetTimeSpan(reader.GetOrdinal("HoraFin")),

                // Mapeo de la Fecha directamente del resultado del SP (usado como Horario.Fecha)
                Fecha = reader.GetDateTime(reader.GetOrdinal("FechaHorario")), // El SP usa alias FechaHorario

                Calendario = new Calendario
                {
                    // Asumiendo que HorarioCalendarioID no se devuelve o no es necesario.
                    // Si se necesita el ID de Calendario, se debe añadir al SP de búsqueda.
                    Fecha = reader.GetDateTime(reader.GetOrdinal("FechaHorario"))
                },
                Doctor = new Doctor
                {
                    DoctorID = reader.GetInt32(reader.GetOrdinal("HorarioDoctorID")),
                    Paterno = reader.GetString(reader.GetOrdinal("DoctorPaterno")),
                    Materno = reader.GetString(reader.GetOrdinal("DoctorMaterno")),
                    Nombres = reader.GetString(reader.GetOrdinal("DoctorNombres")),
                },
                TurnoConstante = new TurnoConstante
                {
                    TurnoConstanteID = reader.GetInt32(reader.GetOrdinal("HorarioTurnoConstanteID")),
                    Descripcion = reader.GetString(reader.GetOrdinal("TurnoDescripcion"))
                },
            };
        }

        public async Task<IEnumerable<HorarioFiltroDto>> BuscarHorarioPorFiltroAsync(
            int? horarioId = null,
            string? doctorBusqueda = null,
            DateTime? fecha = null,
            int? especialidadId = null)
        {
            const string spFiltrarHorarioDoctor = "dbo.SpFiltrarHorarioDoctor";
            List<HorarioFiltroDto> horarios = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spFiltrarHorarioDoctor);

            // Mapeo de parámetros de entrada al SP
            // Nota: El SP no usa @HorarioID, se omite aquí.
            comando.Parameters.Add(new SqlParameter("@DoctorBusqueda", SqlDbType.NVarChar, 150) { Value = (object?)doctorBusqueda ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Fecha", SqlDbType.Date) { Value = (object?)fecha ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@EspecialidadID", SqlDbType.Int) { Value = (object?)especialidadId ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                horarios.Add(new HorarioFiltroDto
                {
                    HorarioId = reader.GetInt32(reader.GetOrdinal("HorarioID")),
                    NombreCompletoDoctor  = reader.GetString(reader.GetOrdinal("NombreCompletoDoctor")),
                    CargoTipoContrato = reader.GetString(reader.GetOrdinal("Cargo")),
                    Especialidad = reader.GetString(reader.GetOrdinal("Especialidad")),
                    Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                    Turno = reader.GetString(reader.GetOrdinal("Turno"))
                });
            }
            return horarios;
        }

        public async Task<bool> VerificarTraslapeAsyncDos(Horario horario)
        {
            const string spVerificarHorarioExistente = "dbo.SpVerificarHorarioExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarHorarioExistente);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@HorarioDoctorID", SqlDbType.Int) { Value = horario.Doctor.DoctorID });
            // Se usa @Fecha (DATE) en lugar de @HorarioCalendarioID (INT) para coincidir con el SP
            sqlComando.Parameters.Add(new SqlParameter("@Fecha", SqlDbType.Date) { Value = horario.Fecha });
            sqlComando.Parameters.Add(new SqlParameter("@HorarioTurnoConstanteID", SqlDbType.Int) { Value = horario.TurnoConstante.TurnoConstanteID });
            sqlComando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = horario.HoraInicio });
            sqlComando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = horario.HoraInicio });
            // Parámetro opcional para la exclusión en edición
            sqlComando.Parameters.Add(new SqlParameter("@HorarioID", SqlDbType.Int) { Value = (object?)horario.HorarioID ?? DBNull.Value });

            var resultado = await sqlComando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
    }
}