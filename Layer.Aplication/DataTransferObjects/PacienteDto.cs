namespace Layer.Aplication.DataTransferObjects
{
    public class PacienteDto
    {
    }

    public class PacienteCrearDto
    {
        public int PacienteTipoDocumentoId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string NumeroDocumento { get; set; } = string.Empty;
        public string NumeroHistoriaClinica { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public int DivisionTerritorialId { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public int Estado { get; set; }
    }

    public class PacienteEditarDto
    {
        public int PacienteId { get; set; }
        public int PacienteTipoDocumentoId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string NumeroDocumento { get; set; } = string.Empty;
        public string NumeroHistoriaClinica { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public int DivisionTerritorialId { get; set; }
        public string Direccion { get; set; } = string.Empty;
    }

    public class PacienteEditarMovilDto
    {
        public int PacienteId { get; set; }
        public string? Telefono { get; set; }

        public string? Direccion { get; set; }

        public int? DivisionTerritorialId { get; set; }

        public string? Correo { get; set; }

    }

    public class PacienteListarDto
    {
        public int PacienteId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string NumeroHistoriaClinica { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string DivisionTerritorial { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

    }

    public class PacienteBuscarDto
    {
        public int PacienteId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string NumeroHistoriaClinica { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string DivisionTerritorial { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public int Estado { get; set; }

    }
    public class PacienteBuscarParaRegistroDto
    {
        public int PacienteId { get; set; }
        public string Paterno { get; set; } = string.Empty;
        public string Materno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public int TipoDocumento { get; set; } 
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string NumeroHistoriaClinica { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public int DivisionTerritorial { get; set; } 
        public string Tipo { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

    }

    public class PacienteActivacionMovilDto
    {
        public string NumeroHistoriaClinica { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public int PacienteTipoDocumentoID { get; set; }
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public int DivisionTerritorialID { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }

    public class PacienteActivaciondDependienteResponsableMovilDto
    {
        public string NumeroHistoriaClinica { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public int PacienteTipoDocumentoID { get; set; }
        public string NumeroDocumento { get; set; } = string.Empty;
        public char Sexo { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public int DivisionTerritorialID { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public int ResponsableUsuarioID { get; set; }
        public int TipoFamiliarID { get; set; }
    }

    public class RegistrarResponsablePacienteDto
    {
        public int ResponsableUsuarioId { get; set; }

        public int PacienteACargoId { get; set; }
        public int Parentesco { get; set; }
    }


    public enum EstadoPacienteDto
    {
        PacienteActivo = 11,
        PacienteInactivo = 12,
        PacienteReferido = 13,
        PacienteDerivado = 14,
        PacienteObservacion = 15
    }
}
