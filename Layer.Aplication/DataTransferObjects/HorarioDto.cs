using System.ComponentModel.DataAnnotations;

namespace Layer.Aplication.DataTransferObjects
{
    public class HorarioDTO
    {
        public int HorarioID { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        // Datos del Doctor (para visualización)
        public int DoctorID { get; set; }
        public string DoctorNombreCompleto { get; set; } = string.Empty;

        // Datos del Turno (para visualización)
        public int TurnoConstanteID { get; set; }
        public string TurnoDescripcion { get; set; } = string.Empty;
    }

    public class HorarioCrearDto 
    {
        public DateTime Fecha { get; set; }
        public int DoctorID { get; set; }
        public int TurnoConstanteID { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
    }

    public class HorarioCrearListaDto
    {
        public List <HorarioCrearDto> Horarios { get; set; } = [];
        public int DoctorID { get; set; }
        public int TurnoID { get; set; }
    }

    public class HorarioEditarDto : HorarioCrearDto
    {
        public int HorarioID { get; set; }
    }

    public class HorarioFiltroDto
    {
        public int HorarioId { get; set; }
        public string NombreCompletoDoctor { get; set; } = string.Empty;
        public string CargoTipoContrato { get; set; } = string.Empty; // Mapea TCO.Descripcion (Cargo)
        public string Especialidad { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Turno { get; set; } = string.Empty; // Mapea TC.Turno

        // Asumimos que estas horas son devueltas por el SP para ser funcionales
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
    }
}
