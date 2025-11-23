namespace Layer.Domain.Validation
{
    public class PatronExpresion
    {
        public const string LETRAS_ESPACIO = @"^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$";
        public const string LETRAS_NUMEROS_ESPACIO = @"^[A-Za-zÁÉÍÓÚáéíóúÑñ0-9\s]+$";
        public const string NUMERICO = @"^\d+$";
        public const string ALFANUMERICO = @"^[a-zA-Z0-9]+$";
        public const string DIRECCION = @"^[a-zA-Z0-9\s#\-\.\u00C0-\u00FF]+$";
        public const string EMAIL = @"^[\w\.-]+@[\w\.-]+\.\w{2,}$";
        public const string FECHA_DDMMYYYY = @"^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/(19|20)\d\d$";
        public const string ESTADO_DOCTOR = "^[1234]$";
        public const string ESTADO_PACIENTE = "^(10|11)$";
        public const string ESTADO_GENERAL = "^(20|21)$";
        public const string ESTADO_CITAS = "^(30|31|32|33)$";

        //TIPOS DE DOCUMENTOS
        public const string DNI_PERUANO = @"^\d{8}$"; // 8 dígitos exactos
        public const string CARNET_EXTRANJERIA = @"^(\d{9}|[A-Z]\d{8})$"; // 9 dígitos o 1 letra + 8 dígitos
        public const string PASAPORTE = @"^[A-Z0-9]{6,9}$"; // 6-9 caracteres alfanuméricos mayúsculas
        public const string PTP = @"^(\d{9}|[A-Z]\d{8})$"; // Similar al carnet de extranjería
        public const string CEDULA_IDENTIDAD = @"^\d{8,12}$"; // 8-12 dígitos
        public const string PARTIDA_NACIMIENTO = @"^[A-Z0-9\-\s]{4,20}$"; // 4-20 caracteres alfanuméricos, guiones y espacios
        public const string SIN_DOCUMENTO = @"^(SIN\s?DOCUMENTO|S\/D|)$"; // Vacío, "SIN DOCUMENTO" o "S/D"
    }
}
