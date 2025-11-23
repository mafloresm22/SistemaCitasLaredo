namespace Layer.Aplication.DataTransferObjects
{
    public class CitaDto
    {
    }

    public class CitaCrearDto
    {
        public int PacienteId { get; set; }
        public int DoctorConsultorioHorarioId { get; set; }
        public int TipoConsultaId { get; set; }
        public int MotivoConsultaId { get; set; }
        public DateTime FechaCita { get; set; } = DateTime.Now.Date;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int Estado { get; set; }
    }

    public class CitaReservarSlotDto // Nuevo nombre para claridad
    {
        public int PacienteId { get; set; }
        public int DoctorConsultorioHorarioId { get; set; }
        public DateTime FechaCita { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
    }

    public class CitaConfirmarPagoDto
    {
        public string CodigoTicket { get; set; } = string.Empty; // Clave para buscar
        public int TipoConsultaId { get; set; }
        public int MotivoConsultaId { get; set; }
    }

    public class CitaEditarDto
    {
        public int CitaId { get; set; }
        public int DoctorConsultorioHorarioId { get; set; }
        public int TipoConsultaId { get; set; }
        public int MotivoConsultaId { get; set; }
        public DateTime FechaCita { get; set; } = DateTime.Now.Date;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
    }

    public class CitaBuscarDto
    {
        public int CitaID { get; set; }
        public string CodigoTicket { get; set; } = string.Empty;
        public string PacienteNombre { get; set; } = string.Empty;
        public string PacientePaterno { get; set; } = string.Empty;
        public string PacienteMaterno { get; set; } = string.Empty;
        public DateTime FechaCita { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string DoctorNombre { get; set; } = string.Empty;
        public string DoctorPaterno { get; set; } = string.Empty;
        public string DoctorMaterno { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public int ConsultorioPiso { get; set; }
        public int ConsultorioNumero { get; set; }
        public string MotivoConsulta { get; set; } = string.Empty;
        public string TipoConsulta { get; set; } = string.Empty;
        public decimal MontoTotal { get; set; }
        public int Estado { get; set; }
    }

    public class CitaListarDto
    {
        public int CitaID { get; set; }
        public string CodigoTicket { get; set; } = string.Empty;
        public string PacienteNombre { get; set; } = string.Empty;
        public string PacientePaterno { get; set; } = string.Empty;
        public string PacienteMaterno { get; set; } = string.Empty;
        public DateTime FechaCita { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string DoctorNombre { get; set; } = string.Empty;
        public string DoctorPaterno { get; set; } = string.Empty;
        public string DoctorMaterno { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public int ConsultorioPiso { get; set; }
        public int ConsultorioNumero { get; set; }
        public string MotivoConsulta { get; set; } = string.Empty;
        public string TipoConsulta { get; set; } = string.Empty;
        public decimal MontoTotal { get; set; }
        public int Estado { get; set; }
    }

    public class CitaListarPorUsuarioDto
    {
        public int CitaID { get; set; }
        public string CodigoTicket { get; set; } = string.Empty;
        public string PacienteNombre { get; set; } = string.Empty;
        public string PacientePaterno { get; set; } = string.Empty;
        public string PacienteMaterno { get; set; } = string.Empty;
        public DateTime FechaCita { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string DoctorNombre { get; set; } = string.Empty;
        public string DoctorPaterno { get; set; } = string.Empty;
        public string DoctorMaterno { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public int ConsultorioPiso { get; set; }
        public int ConsultorioNumero { get; set; }
        public int Estado { get; set; }
    }

    public class CitasPacienteUsuarioDto
    {
        public int CitaID { get; set; }
        public string CodigoTicket { get; set; } = string.Empty;
        public DateTime FechaCita { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int Estado { get; set; }
        public string PacienteNombreCompleto { get; set; } = string.Empty; // P.Nombres + P.Paterno + P.Materno
        public string RolEnCita { get; set; } = string.Empty;
        public string DoctorNombreCompleto { get; set; } = string.Empty; // D.Nombres + D.Paterno + D.Materno
        public string Especialidad { get; set; } = string.Empty;
        public int ConsultorioPiso { get; set; }
        public int ConsultorioNumero { get; set; }
    }

    public enum EstadoCitaDto
    {
        Pendiente = 41,
        Finalizada = 42,
        Cancelada = 43,
        Reprogramada = 44,
        NoAsistio = 45
    }

}
