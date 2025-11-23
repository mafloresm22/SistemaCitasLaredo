using Layer.Domain.Entities;
using Layer.Domain.Enums;
using Microsoft.Data.SqlClient;
using Persistence.DataAccess;
using Persistence.Repositories.Interfaces;
using System.Data;
using static Layer.Domain.Entities.Cita;


namespace Persistence.Repositories.SqlServer
{
    public class CitaSqlServer(IDataAccess iDataAccess) : ICitaRepositorio
    {
        private readonly IDataAccess _iDataAccess = iDataAccess;

        // En CitaSqlServer.cs, método VerificarSiCitaExisteAsync

        public async Task<bool> VerificarSiCitaExisteAsync(int citaDoctorConsultorioHorarioID, DateTime fechaCita, TimeSpan horaInicio, TimeSpan horaFin)
        {
            const string spVerificarCitaExistente = "dbo.SpVerificarSiCitaExiste";
            using var comando = _iDataAccess.CrearComando(spVerificarCitaExistente);

            comando.Parameters.Add(new SqlParameter("@CitaDoctorConsultorioHorarioID", SqlDbType.Int) { Value = citaDoctorConsultorioHorarioID });

            // CLAVE: Corregir de SqlDbType.DateTime a SqlDbType.Date (más preciso con el SP)
            comando.Parameters.Add(new SqlParameter("@FechaCita", SqlDbType.Date) { Value = fechaCita.Date });

            comando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = horaInicio });
            comando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = horaFin });

            var resultado = await comando.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }

        private static Cita MapearCita(SqlDataReader reader)
        {
            // Obtener ordinales de antemano para mapeo limpio y robusto
            int ordMotivoConsulta = reader.GetOrdinal("MotivoConsulta");
            int ordTipoConsulta = reader.GetOrdinal("TipoConsulta");

            // Para ser robustos, también se debería manejar Nulos en nombres, paterno, materno, etc., 
            // si esos campos en las tablas Paciente o Doctor son NULLables.
            int ordNombresPaciente = reader.GetOrdinal("PacienteNombre");
            int ordPaternoPaciente = reader.GetOrdinal("PacientePaterno");
            int ordMaternoPaciente = reader.GetOrdinal("PacienteMaterno");
            int ordMontoTotal = reader.GetOrdinal("MontoTotal");

            // ... (otros ordinales)

            return new Cita
            {
                CitaID = reader.GetInt32(reader.GetOrdinal("CitaID")),
                CodigoTicket = reader.GetString(reader.GetOrdinal("CodigoTicket")),
                DetalleCita = new DetalleCita
                {
                    Paciente = new Paciente
                    {
                        // Mapeo seguro para nombres del paciente (si fueran NULLables)
                        Nombres = reader.IsDBNull(ordNombresPaciente) ? string.Empty : reader.GetString(ordNombresPaciente),
                        Paterno = reader.IsDBNull(ordPaternoPaciente) ? string.Empty : reader.GetString(ordPaternoPaciente),
                        Materno = reader.IsDBNull(ordMaternoPaciente) ? string.Empty : reader.GetString(ordMaternoPaciente),
                    },
                },
                FechaCita = reader.GetDateTime(reader.GetOrdinal("FechaCita")),
                HoraInicio = reader.GetTimeSpan(reader.GetOrdinal("HoraInicio")),
                HoraFin = reader.GetTimeSpan(reader.GetOrdinal("HoraFin")),

                // Mapeo de Doctor y Consultorio (asumo que estos son NOT NULL por INNER JOIN)
                DoctorConsultorioHorario = new DoctorConsultorioHorario
                {
                    Doctor = new Doctor
                    {
                        Nombres = reader.GetString(reader.GetOrdinal("DoctorNombre")),
                        Paterno = reader.GetString(reader.GetOrdinal("DoctorPaterno")),
                        Materno = reader.GetString(reader.GetOrdinal("DoctorMaterno")),
                        Especialidad = new Especialidad
                        {
                            Descripcion = reader.GetString(reader.GetOrdinal("Especialidad")),
                        },
                    },
                    Consultorio = new Consultorio
                    {
                        Piso = reader.GetInt32(reader.GetOrdinal("ConsultorioPiso")),
                        Numero = reader.GetInt32(reader.GetOrdinal("ConsultorioNumero")),
                    },
                },

                // CORRECCIÓN CLAVE: Usar IsDBNull para MotivoConsulta
                MotivoConsulta = new MotivoConsulta
                {
                    Descripcion = reader.IsDBNull(ordMotivoConsulta) ? string.Empty : reader.GetString(ordMotivoConsulta),
                },

                // CORRECCIÓN CLAVE: Usar IsDBNull para TipoConsulta
                TipoConsulta = new TipoConsulta
                {
                    Descripcion = reader.IsDBNull(ordTipoConsulta) ? string.Empty : reader.GetString(ordTipoConsulta),
                },

                MontoTotal = reader.IsDBNull(ordMontoTotal) ? 0.00M : reader.GetDecimal(ordMontoTotal),
                Estado = (EstadoCita)reader.GetInt32(reader.GetOrdinal("Estado"))
            };
        }

        public async Task<IEnumerable<Cita>> BuscarCitasAsync(int? citaId = null, string? codigoTicket = null, DateTime? fechaCita = null, DateTime? fechaInicio = null, DateTime? fechaFin = null, EstadoCita? estado = null)
        {
            const string spBuscarCitas = "dbo.SpBuscarCitas";
            List<Cita> citas = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarCitas);
            comando.Parameters.Add(new SqlParameter("@CitaID", SqlDbType.Int) { Value = (object?)citaId ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@CodigoTicket", SqlDbType.NChar, 9) { Value = (object?)codigoTicket ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@FechaCita", SqlDbType.Date) { Value = (object?)fechaCita ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@FechaInicio", SqlDbType.Date) { Value = (object?)fechaInicio ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@FechaFin", SqlDbType.Date) { Value = (object?)fechaFin ?? DBNull.Value });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (object?)estado ?? DBNull.Value });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                citas.Add(MapearCita(reader));
            }
            return citas;
        }

        public async Task<string> CrearCitaAsync(Cita cita)
        {
            const string spCrearCita = "dbo.SpCrearCita";
            using var dbComando = _iDataAccess.CrearComando(spCrearCita);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@PacienteID", SqlDbType.Int) { Value = cita.DetalleCita.Paciente.PacienteID });
            comando.Parameters.Add(new SqlParameter("@CitaDoctorConsultorioHorarioID", SqlDbType.Int) { Value = cita.DoctorConsultorioHorarioID });
            comando.Parameters.Add(new SqlParameter("@FechaCita", SqlDbType.Date) { Value = cita.FechaCita });
            comando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = cita.HoraInicio });
            comando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = cita.HoraFin });
            var codigoTicketObj = await comando.ExecuteScalarAsync();

            if (codigoTicketObj == null || codigoTicketObj == DBNull.Value)
            {
                throw new InvalidOperationException("El Stored Procedure no devolvió el Código de Ticket.");
            }
            // Se convierte el resultado a string y se eliminan posibles espacios en blanco (NCHAR en SQL)
            return codigoTicketObj.ToString()!.Trim();
        }

        public async Task EditarCitaAsync(Cita cita)
        {
            const string spEditarCita = "dbo.SpEditarCita";
            using var dbComando = _iDataAccess.CrearComando(spEditarCita);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@CitaID", SqlDbType.Int) { Value = cita.CitaID });
            comando.Parameters.Add(new SqlParameter("@CitaDoctorConsultorioHorarioID", SqlDbType.Int) { Value = cita.DoctorConsultorioHorarioID });
            comando.Parameters.Add(new SqlParameter("@CitaTipoConsultaID", SqlDbType.Int) { Value = cita.TipoConsultaID });
            comando.Parameters.Add(new SqlParameter("@CitaMotivoConsultaID", SqlDbType.Int) { Value = cita.MotivoConsultaID });
            comando.Parameters.Add(new SqlParameter("@FechaCita", SqlDbType.Date) { Value = cita.FechaCita });
            comando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = cita.HoraInicio });
            comando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = cita.HoraFin });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoCitaAsync(int citaId, EstadoCita nuevoEstado)
        {
            const string spCambiarEstadoCita = "dbo.SpCambiarEstadoCita";
            using var dbComando = _iDataAccess.CrearComando(spCambiarEstadoCita);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@CitaID", SqlDbType.Int) { Value = citaId });
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)nuevoEstado });
            await comando.ExecuteNonQueryAsync();
        }
        public async Task<List<Cita>> ListarCitasPorEstadoAsync(EstadoCita estado)
        {
            const string spListarCitasPorEstado = "dbo.SpListarCitasPorEstado";
            using var dbComando = _iDataAccess.CrearComando(spListarCitasPorEstado);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado });
            var citas = new List<Cita>();
            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                citas.Add(MapearCita(reader));
            }
            return citas;
        }

        public async Task<List<Cita>> ListarCitasPorUsuarioAsync(int usuarioId)
        {
            const string spListarCitasPorUsuario = "dbo.SpListarCitasPorUsuario";
            List<Cita> citas = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spListarCitasPorUsuario);
            comando.Parameters.Add(new SqlParameter("@UsuarioID", SqlDbType.Int) { Value = usuarioId });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                citas.Add(new Cita
                {
                    CitaID = reader.GetInt32(reader.GetOrdinal("CitaID")),
                    CodigoTicket = reader.GetString(reader.GetOrdinal("CodigoTicket")),
                    DetalleCita = new DetalleCita
                    {
                        Paciente = new Paciente
                        {
                            Nombres = reader.GetString(reader.GetOrdinal("PacienteNombre")),
                            Paterno = reader.GetString(reader.GetOrdinal("PacientePaterno")),
                            Materno = reader.GetString(reader.GetOrdinal("PacienteMaterno")),
                        },
                    },
                    FechaCita = reader.GetDateTime(reader.GetOrdinal("FechaCita")),
                    HoraInicio = reader.GetTimeSpan(reader.GetOrdinal("HoraInicio")),
                    HoraFin = reader.GetTimeSpan(reader.GetOrdinal("HoraFin")),

                    // Mapeo de Doctor y Consultorio (asumo que estos son NOT NULL por INNER JOIN)
                    DoctorConsultorioHorario = new DoctorConsultorioHorario
                    {
                        Doctor = new Doctor
                        {
                            Nombres = reader.GetString(reader.GetOrdinal("DoctorNombre")),
                            Paterno = reader.GetString(reader.GetOrdinal("DoctorPaterno")),
                            Materno = reader.GetString(reader.GetOrdinal("DoctorMaterno")),
                            Especialidad = new Especialidad
                            {
                                Descripcion = reader.GetString(reader.GetOrdinal("Especialidad")),
                            },
                        },
                        Consultorio = new Consultorio
                        {
                            Piso = reader.GetInt32(reader.GetOrdinal("ConsultorioPiso")),
                            Numero = reader.GetInt32(reader.GetOrdinal("ConsultorioNumero")),
                        },
                    },
                    Estado = (EstadoCita)reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }
            return citas;
        }
        public async Task AnularCitaAsync(string codigoTicket)
        {
            const string spAnularCita = "dbo.SpAnularCita";
            using var dbComando = _iDataAccess.CrearComando(spAnularCita);
            var comando = (SqlCommand)dbComando;
            comando.Parameters.Add(new SqlParameter("@CodigoTicket", SqlDbType.NChar, 9) { Value = codigoTicket });
            await comando.ExecuteNonQueryAsync();
        }

        public async Task<(decimal MontoEspecialidad, decimal DescuentoPorcentaje)> CalcularMontoCitaAsync(int doctorConsultorioHorarioId, int tipoConsultaId)
        {
            const string spName = "dbo.SpObtenerMontoBaseYDescuento";

            using var dbComando = _iDataAccess.CrearComando(spName);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@DoctorConsultorioHorarioID", SqlDbType.Int) { Value = doctorConsultorioHorarioId });
            comando.Parameters.Add(new SqlParameter("@TipoConsultaID", SqlDbType.Int) { Value = tipoConsultaId });

            decimal montoEspecialidad = 0.00M;
            decimal descuentoPorcentaje = 0.00M;

            using var reader = await comando.ExecuteReaderAsync();

            // --- LÍNEA DE DIAGNÓSTICO CLAVE ---
            bool seEncontroFila = await reader.ReadAsync();
            Console.WriteLine($"[DEBUG REPO] SP devolvió una fila: {seEncontroFila}");
            // -----------------------------------

            if (seEncontroFila)
            {
                montoEspecialidad = reader.IsDBNull(0) ? 0.00M : reader.GetDecimal(0);
                descuentoPorcentaje = reader.IsDBNull(1) ? 0.00M : reader.GetDecimal(1);

                // --- SEGUNDA LÍNEA DE DIAGNÓSTICO ---
                Console.WriteLine($"[DEBUG REPO] Valores leídos: {montoEspecialidad} / {descuentoPorcentaje}");
                // -------------------------------------
            }

            return (montoEspecialidad, descuentoPorcentaje);
        }


        public async Task<bool> VerificarRangoHorarioDoctorAsync(int doctorConsultorioHorarioId, TimeSpan horaInicio, TimeSpan horaFin)
        {
            const string spVerificarRangoHorarioDoctor = "dbo.SpVerificarRangoHorario";

            using var dbComando = _iDataAccess.CrearComando(spVerificarRangoHorarioDoctor);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@DoctorConsultorioHorarioID", SqlDbType.Int) { Value = doctorConsultorioHorarioId });
            comando.Parameters.Add(new SqlParameter("@HoraInicio", SqlDbType.Time) { Value = horaInicio });
            comando.Parameters.Add(new SqlParameter("@HoraFin", SqlDbType.Time) { Value = horaFin });

            var resultado = await comando.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }

        public async Task EditarCitaPagoAsync(string codigoTicket, int tipoConsultaId, int motivoConsultaId, decimal monto)
        {
            const string spEditarCitaPago = "dbo.SpEditarCitaPago";

            using var dbComando = _iDataAccess.CrearComando(spEditarCitaPago);
            var comando = (SqlCommand)dbComando;

            comando.Parameters.Add(new SqlParameter("@CodigoTicket", SqlDbType.NChar, 9) { Value = codigoTicket });
            comando.Parameters.Add(new SqlParameter("@CitaTipoConsultaID", SqlDbType.Int) { Value = tipoConsultaId });
            comando.Parameters.Add(new SqlParameter("@CitaMotivoConsultaID", SqlDbType.Int) { Value = motivoConsultaId });
            comando.Parameters.Add(new SqlParameter("@MontoTotal", SqlDbType.Decimal) { Value = monto });
            await comando.ExecuteNonQueryAsync();

            var resultado = await comando.ExecuteScalarAsync();
        }

        public async Task<IEnumerable<Cita>> BuscarCitasPorTicketAsync(string codigoTicket)
        {
            const string spBuscarCitaPorTicket = "dbo.SpBuscarCitaPorTicket";
            List<Cita> citas = [];

            using var comando = (SqlCommand)_iDataAccess.CrearComando(spBuscarCitaPorTicket);
            comando.Parameters.Add(new SqlParameter("@CodigoTicket", SqlDbType.NChar, 9) { Value = codigoTicket });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                // LLAMAR AL MÉTODO GENERAL DE MAPEO O MAPEAR MANUALMENTE TODOS LOS CAMPOS NECESARIOS
                citas.Add(new Cita
                {
                    CitaID = reader.GetInt32(reader.GetOrdinal("CitaID")),
                    CodigoTicket = reader.GetString(reader.GetOrdinal("CodigoTicket")),

                    // Los campos necesarios para el servicio
                    Estado = (EstadoCita)reader.GetInt32(reader.GetOrdinal("Estado")), // ¡NECESARIO PARA LA VALIDACIÓN!
                    DoctorConsultorioHorarioID = reader.GetInt32(reader.GetOrdinal("DoctorConsultorioHorarioID")), // NECESARIO PARA EL CÁLCULO

                    // Si el servicio usa la propiedad de navegación, debe mapear el objeto:
                    DoctorConsultorioHorario = new DoctorConsultorioHorario
                    {
                        DoctorConsultorioHorarioID = reader.GetInt32(reader.GetOrdinal("DoctorConsultorioHorarioID"))
                    },
                    FechaCita = reader.GetDateTime(reader.GetOrdinal("FechaCita")),
                    HoraInicio = reader.GetTimeSpan(reader.GetOrdinal("HoraInicio")),
                    HoraFin = reader.GetTimeSpan(reader.GetOrdinal("HoraFin")),
                    MontoTotal = reader.GetDecimal(reader.GetOrdinal("MontoTotal"))
                });
            }
            return citas;
        }

        public async Task<IEnumerable<CitasPacienteUsuario>> ListarCitasUsuarioYResponsableAsync(int usuarioActualID)
        {
            const string spListarCitas = "dbo.SpListarCitasUsuarioYResponsable";
            List<CitasPacienteUsuario> citas = [];

            using var dbComando = _iDataAccess.CrearComando(spListarCitas);
            var comando = (SqlCommand)dbComando;

            // Parámetro requerido por el SP
            comando.Parameters.Add(new SqlParameter("@UsuarioActualID", SqlDbType.Int) { Value = usuarioActualID });

            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                // Mapeo de los resultados del SP al CitaDetalleDTO
                citas.Add(new CitasPacienteUsuario
                {
                    CitaID = reader.GetInt32(reader.GetOrdinal("CitaID")),
                    CodigoTicket = reader.GetString(reader.GetOrdinal("CodigoTicket")),
                    FechaCita = reader.GetDateTime(reader.GetOrdinal("FechaCita")).Date, // Obtener solo la fecha

                    // Manejo de TimeSpan para Horas
                    HoraInicio = reader.GetTimeSpan(reader.GetOrdinal("HoraInicio")),
                    HoraFin = reader.GetTimeSpan(reader.GetOrdinal("HoraFin")),

                    // Concatenación de nombres de Paciente y Doctor (asumiendo que el SP los devuelve separados)
                    PacienteNombreCompleto = $"{reader.GetString(reader.GetOrdinal("PacienteNombre"))} {reader.GetString(reader.GetOrdinal("PacientePaterno"))} {reader.GetString(reader.GetOrdinal("PacienteMaterno"))}",
                    DoctorNombreCompleto = $"{reader.GetString(reader.GetOrdinal("DoctorNombre"))} {reader.GetString(reader.GetOrdinal("DoctorPaterno"))} {reader.GetString(reader.GetOrdinal("DoctorMaterno"))}",

                    // Datos de Especialidad y Consultorio
                    Especialidad = reader.GetString(reader.GetOrdinal("Especialidad")),
                    ConsultorioPiso = reader.GetInt32(reader.GetOrdinal("ConsultorioPiso")),
                    ConsultorioNumero = reader.GetInt32(reader.GetOrdinal("ConsultorioNumero")),

                    // Rol y Estado
                    RolEnCita = reader.GetString(reader.GetOrdinal("RolEnCita")), // Campo del CASE del SP
                    Estado = reader.GetInt32(reader.GetOrdinal("Estado"))
                });
            }

            return citas;
        }
    }
}
