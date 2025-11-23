using Layer.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Layer.Aplication.DataTransferObjects
{
    public class DoctorConsultorioHorarioDto
    {
    }

    public class DCHAsignacionDto
    {
        public int DoctorConsultorioHorarioID { get; set; }
        public EstadoGeneral Estado { get; set; }

        // Datos del Doctor
        public string DoctorNombreCompleto { get; set; } = string.Empty;
        public string EspecialidadDescripcion { get; set; } = string.Empty;

        // Datos del Consultorio
        public int ConsultorioPiso { get; set; }
        public int ConsultorioNumero { get; set; }

        // Datos del Horario
        public DateTime FechaHorario { get; set; }
        public string PeriodoDescripcion { get; set; } = string.Empty;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string TurnoDescripcion { get; set; } = string.Empty;
    }

    public class DCHCrearDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del Consultorio es requerido.")]
        public int ConsultorioID { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del Horario es requerido.")]
        public int HorarioID { get; set; }

        [Required]
        public EstadoGeneral Estado { get; set; } = EstadoGeneral.Activo;
    }
    public class DCHEditarDto : DCHCrearDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de la asignación es requerido.")]
        public int DoctorConsultorioHorarioID { get; set; }
    }

    public class DCHSlotCitaDto
    {
        public int DoctorConsultorioHorarioID { get; set; }
        public string DoctorNombreCompleto { get; set; } = string.Empty;
        public int ConsultorioPiso { get; set; }
        public int ConsultorioNumero { get; set; }
        public string HoraInicioSlot { get; set; } = string.Empty; // Ej: "08:00"
        public string HoraFinSlot { get; set; } = string.Empty;     // Ej: "08:30"
    }
    public enum EstadoDoctorConsultorioHorarioDto
    {
        Activo = 31,
        Inactivo = 32
    }
}
