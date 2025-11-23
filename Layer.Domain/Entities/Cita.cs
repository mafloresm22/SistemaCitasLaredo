using Layer.Domain.Enums;
using Layer.Domain.Validation;

namespace Layer.Domain.Entities
{
    public class Cita
    {
        public int CitaID { get; set; }
        public int DoctorConsultorioHorarioID { get; set; }
        public DoctorConsultorioHorario DoctorConsultorioHorario { get; set; } = null!;
        public int TipoConsultaID { get; set; }
        public TipoConsulta TipoConsulta { get; set; } = null!;
        public int MotivoConsultaID { get; set; }
        public MotivoConsulta MotivoConsulta { get; set; } = null!;
        public DateTime FechaCita { get; set; } = DateTime.Now.Date;
        public string CodigoTicket { get; set; } = string.Empty;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public decimal MontoTotal { get; set; }
        public EstadoCita Estado { get; set; }
        public List<DetalleCita> DetalleCitas { get; set; } = new();
        public DetalleCita DetalleCita { get; set; } = null!;

        public void ValidacionesCita()
        {
            ValidarDoctorConsultorioHorario();
            //ValidarTipoConsulta();
            //ValidarMotivoConsulta();
            ValidarFechaCita();
            //ValidarCodigoTicket();
            ValidarHoraInicio();
            ValidarHoraFin();
            ValidarMontoTotal();
            //ValidarEstado();
        }

        private void ValidarDoctorConsultorioHorario()
        {
            const string doctorConsultorioHorario = "Doctor, consultorio y horario de la cita";
            ValidadorPropiedad.ObjetoNulo(DoctorConsultorioHorario, doctorConsultorioHorario);
            if (DoctorConsultorioHorario.DoctorConsultorioHorarioID <= 0)
                throw new ArgumentException($"El campo '{doctorConsultorioHorario}' no puede estar vacío o en su valor por defecto.");
        }
        private void ValidarTipoConsulta()
        {
            const string tipoConsulta = "Tipo de consulta de la cita";
            ValidadorPropiedad.ObjetoNulo(TipoConsulta, tipoConsulta);
            if (TipoConsulta.TipoConsultaID <= 0)
                throw new ArgumentException($"El campo '{tipoConsulta}' no puede estar vacío o en su valor por defecto.");
        }
        private void ValidarMotivoConsulta()
        {
            const string motivoConsulta = "Motivo de consulta de la cita";
            ValidadorPropiedad.ObjetoNulo(MotivoConsulta, motivoConsulta);
            if (MotivoConsulta.MotivoConsultaID <= 0)
                throw new ArgumentException($"El campo '{motivoConsulta}' no puede estar vacío o en su valor por defecto.");
        }

        private void ValidarFechaCita()
        {
            const string fechaCita = "Fecha de la cita";
            ValidadorPropiedad.TextoNoVacio(FechaCita.ToString(), fechaCita);
            if (FechaCita < DateTime.Now.Date)
                throw new ArgumentException($"El campo '{fechaCita}' no puede ser una fecha pasada.");
        }

        //private void ValidarCodigoTicket()
        //{
        //    const string codigoTicket = "Código del ticket";
        //    const string mensajeInfraccion = "El código del ticket solo puede contener letras, números y guiones (máximo 20 caracteres).";
        //    ValidadorPropiedad.TextoNoVacio(CodigoTicket, codigoTicket);
        //    ValidadorPropiedad.LongitudMaxima(CodigoTicket, 20, codigoTicket);
        //    ValidadorPropiedad.Formato(CodigoTicket, PatronExpresion.NUMERICO, mensajeInfraccion, codigoTicket);

        //}
        private void ValidarHoraInicio()
        {
            const string horaInicio = "Hora de inicio de la cita";
            ValidadorPropiedad.TextoNoVacio(HoraInicio.ToString(), horaInicio);
        }

        private void ValidarHoraFin()
        {
            const string horaFin = "Hora de fin de la cita";
            ValidadorPropiedad.TextoNoVacio(HoraFin.ToString(), horaFin);
            if (HoraFin <= HoraInicio)
                throw new ArgumentException($"El campo '{horaFin}' debe ser mayor que la hora de inicio.");
        }

        private void ValidarMontoTotal()
        {
            const string montoTotal = "Monto total de la cita";
            ValidadorPropiedad.TextoNoVacio(MontoTotal.ToString(), montoTotal);
            if (MontoTotal < 0)
                throw new ArgumentException($"El campo '{montoTotal}' no puede ser un valor negativo.");
        }

        private void ValidarEstado()
        {
            const string estadoCita = "Estado de la cita";
            if (!Enum.IsDefined(typeof(EstadoCita), Estado))
            {
                throw new ArgumentException($"{estadoCita}: El estado '{Estado}' no es un estado de la Cita válida.");
            }
        }


        public class CitasPacienteUsuario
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

    }
}
