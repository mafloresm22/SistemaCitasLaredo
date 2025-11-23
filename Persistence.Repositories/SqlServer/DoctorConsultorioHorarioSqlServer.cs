using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;
using static Layer.Domain.Entities.DoctorConsultorioHorario;


namespace Persistence.Repositories.SqlServer
{
    public class DoctorConsultorioHorarioSqlServer(IDataAccess iDataAccess) : IDoctorConsultorioHorarioRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        // --- 1. Verificar Existencia --- (Basado en tu código de ejemplo)
        public async Task<bool> VerificarExistenciaAsync(int doctorID, int consultorioID, int horarioID)
        {
            const string spVerificarDoctorConsultorioHorarioExistente = "dbo.SpVerificarDoctorConsultorioHorarioExistente";
            using var comando = _iDataAccess.CrearComando(spVerificarDoctorConsultorioHorarioExistente);

            // Usamos un cast explícito a SqlCommand si CrearComando devuelve IDbCommand genérico
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@DoctorID", SqlDbType.Int) { Value = doctorID });
            sqlComando.Parameters.Add(new SqlParameter("@ConsultorioID", SqlDbType.Int) { Value = consultorioID });
            sqlComando.Parameters.Add(new SqlParameter("@HorarioID", SqlDbType.Int) { Value = horarioID });

            var resultado = await sqlComando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        // --- 2. Crear Asignación ---
        public async Task<int> CrearAsignacionAsync(DoctorConsultorioHorario asignacion)
        {
            const string spCrearDoctorConsultorioHorario = "dbo.SpCrearDoctorConsultorioHorario";
            using var comando = _iDataAccess.CrearComando(spCrearDoctorConsultorioHorario);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@ConsultorioID", SqlDbType.Int) { Value = asignacion.Consultorio.ConsultorioID });
            sqlComando.Parameters.Add(new SqlParameter("@HorarioID", SqlDbType.Int) { Value = asignacion.Horario.HorarioID });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)asignacion.Estado });

            var resultado = await sqlComando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado);
        }

        // --- 3. Editar Asignación ---
        public async Task EditarAsignacionAsync(DoctorConsultorioHorario asignacion)
        {
            const string spEditarDoctorConsultorioHorario = "dbo.SpEditarDoctorConsultorioHorario";
            using var comando = _iDataAccess.CrearComando(spEditarDoctorConsultorioHorario);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@DoctorConsultorioHorarioID", SqlDbType.Int) { Value = asignacion.DoctorConsultorioHorarioID });
            sqlComando.Parameters.Add(new SqlParameter("@ConsultorioID", SqlDbType.Int) { Value = asignacion.Consultorio.ConsultorioID });
            sqlComando.Parameters.Add(new SqlParameter("@HorarioID", SqlDbType.Int) { Value = asignacion.Horario.HorarioID });

            await sqlComando.ExecuteNonQueryAsync();
        }

        // --- 4. Cambiar Estado ---
        public async Task CambiarEstadoAsignacionAsync(int doctorConsultorioHorarioID, EstadoGeneral nuevoEstado)
        {
            const string spCambiarEstadoDoctorConsultorioHorario = "dbo.SpCambiarEstadoDoctorConsultorioHorario";
            using var comando = _iDataAccess.CrearComando(spCambiarEstadoDoctorConsultorioHorario);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@DoctorConsultorioHorarioID", SqlDbType.Int) { Value = doctorConsultorioHorarioID });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });

            await sqlComando.ExecuteNonQueryAsync();
        }

        // --- 5. Buscar Asignaciones ---
        public async Task<IEnumerable<DoctorConsultorioHorario>> BuscarAsignacionesAsync(
            int? doctorConsultorioHorarioID = null,
            int? doctorID = null,
            int? consultorioID = null,
            int? horarioID = null,
            EstadoGeneral? estado = null)
        {
            const string spBuscarDoctorConsultorioHorario = "dbo.SpBuscarDoctorConsultorioHorario";
            List<DoctorConsultorioHorario> doctorConsultorioHorarios = new List<DoctorConsultorioHorario>();

            using var comando = _iDataAccess.CrearComando(spBuscarDoctorConsultorioHorario);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@DoctorConsultorioHorario", SqlDbType.Int) { Value = (object?)doctorConsultorioHorarioID ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@DoctorID", SqlDbType.Int) { Value = (object?)doctorID ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@ConsultorioID", SqlDbType.Int) { Value = (object?)consultorioID ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@HorarioID", SqlDbType.Int) { Value = (object?)horarioID ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = estado.HasValue ? (object)(int)estado.Value : DBNull.Value });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                doctorConsultorioHorarios.Add(MapearAsignacionCompleta(reader));
            }
            return doctorConsultorioHorarios;
        }

        // --- 6. Listar Por Periodo y Estado ---
        public async Task<IEnumerable<DoctorConsultorioHorario>> ListarPorPeriodoYEstadoAsync(
            int? periodoID = null,
            EstadoGeneral? estado = null)
        {
            const string spListarDoctorConsultorioHorarios = "dbo.SpListarDoctorConsultorioHorarioPorEstadoYPeriodo";
            List<DoctorConsultorioHorario> doctorConsultorioHorarios = new List<DoctorConsultorioHorario>();

            using var comando = _iDataAccess.CrearComando(spListarDoctorConsultorioHorarios);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@PeriodoID", SqlDbType.Int) { Value = (object?)periodoID ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = estado.HasValue ? (object)(int)estado.Value : DBNull.Value });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                doctorConsultorioHorarios.Add(MapearAsignacionCompleta(reader));
            }
            return doctorConsultorioHorarios;
        }

        // --- 7. Listar Slots Disponibles ---
        public async Task<IEnumerable<SlotHorarioDisponible>> ListarSlotsDisponiblesAsync(
            int especialidadID,
            int? doctorID,
            string turno,
            DateTime fechaCita)
        {
            const string spListarHorarioDoctorPorTurno = "dbo.SpListarHorarioDoctorPorTurno";
            var slots = new List<SlotHorarioDisponible>();

            using var comando = _iDataAccess.CrearComando(spListarHorarioDoctorPorTurno);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@Especialidad", SqlDbType.Int) { Value = especialidadID });
            sqlComando.Parameters.Add(new SqlParameter("@Doctor", SqlDbType.Int) { Value = (object?)doctorID ?? DBNull.Value });
            sqlComando.Parameters.Add(new SqlParameter("@Turno", SqlDbType.NVarChar, 15) { Value = turno });
            sqlComando.Parameters.Add(new SqlParameter("@FechaCita", SqlDbType.Date) { Value = fechaCita });

            using var reader = await sqlComando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                slots.Add(MapearSlotDisponible(reader));
            }
            return slots;
        }

        // --- 8. Verificar Rango Horario ---
        public async Task<bool> VerificarRangoHorarioAsync(int doctorConsultorioHorarioID, TimeSpan horaInicio, TimeSpan horaFin)
        {
            const string spVerificarRangoHorario = "dbo.SpVerificarRangoHorario";
            using var comando = _iDataAccess.CrearComando(spVerificarRangoHorario);
            var sqlComando = (SqlCommand)comando;

            sqlComando.Parameters.Add(new SqlParameter("@DoctorConsultorioHorarioID", SqlDbType.Int) { Value = doctorConsultorioHorarioID });
            sqlComando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = horaInicio });
            sqlComando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = horaFin });

            var resultado = await sqlComando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) == 1;
        }

        // --- Mapeo General para Buscar/Listar (Función Auxiliar) ---
        private static DoctorConsultorioHorario MapearAsignacionCompleta(SqlDataReader reader)
        {
            // Nota: Este mapeo se basa en el SELECT detallado de dbo.SpBuscarDoctorConsultorioHorario
            return new DoctorConsultorioHorario
            {
                DoctorConsultorioHorarioID = reader.IsDBNull(reader.GetOrdinal("DoctorConsultorioHorarioID")) ? 0 : reader.GetInt32(reader.GetOrdinal("DoctorConsultorioHorarioID")),
                Estado = (EstadoGeneral)reader.GetInt32(reader.GetOrdinal("Estado")),

                Doctor = new Doctor
                {
                    Paterno = reader.GetString(reader.GetOrdinal("Paterno")),
                    Materno = reader.GetString(reader.GetOrdinal("Materno")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                    Especialidad = new Especialidad
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Especialidad"))
                    },
                },
                Horario = new Horario
                {
                    HoraInicio = reader.GetTimeSpan(reader.GetOrdinal("HoraInicio")),
                    HoraFin = reader.GetTimeSpan(reader.GetOrdinal("HoraFin")),
                    TurnoConstante = new TurnoConstante
                    {
                        Descripcion = reader.GetString(reader.GetOrdinal("Turno"))
                    },
                    Calendario = new Calendario
                    {
                        Fecha = reader.GetDateTime(reader.GetOrdinal("FechaHorario")).Date,
                        Periodo = new Periodo
                        {
                            Descripcion = reader.GetString(reader.GetOrdinal("Periodo")),
                        },
                    },
                },
                Consultorio = new Consultorio
                {
                    Piso = reader.GetInt32(reader.GetOrdinal("ConsultorioPiso")),
                    Numero = reader.GetInt32(reader.GetOrdinal("ConsultorioNumero")),
                },
            };
        }

        // --- Mapeo para Slot Horario Disponible (Función Auxiliar) ---
        private static SlotHorarioDisponible MapearSlotDisponible(SqlDataReader reader)
        {
            return new SlotHorarioDisponible
            {
                DoctorConsultorioHorarioID = reader.GetInt32(reader.GetOrdinal("DoctorConsultorioHorarioID")),
                DoctorNombres = reader.GetString(reader.GetOrdinal("DoctorNombres")),
                DoctorPaterno = reader.GetString(reader.GetOrdinal("DoctorPaterno")),
                ConsultorioPiso = reader.GetInt32(reader.GetOrdinal("ConsultorioPiso")),
                ConsultorioNumero = reader.GetInt32(reader.GetOrdinal("ConsultorioNumero")),
                HoraInicioSlot = reader.GetString(reader.GetOrdinal("HoraInicioSlot")),
                HoraFinSlot = reader.GetString(reader.GetOrdinal("HoraFinSlot")),
            };
        }
    }
}