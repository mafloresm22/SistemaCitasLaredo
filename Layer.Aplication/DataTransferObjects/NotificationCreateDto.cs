namespace NotiBridge.Entities.DTOs
{
    public class NotificationCreateDto
    {
        public int nSmtpConfCode { get; set; }
        public string cDescription { get; set; } = string.Empty;
        public List<string> cTo { get; set; } = [];
        public List<string> cToCC { get; set; } = [];
        public List<string> cToCCO { get; set; } = [];
        public string cSubject { get; set; } = string.Empty;
        public string cBody { get; set; } = string.Empty;
        public string cBodyHtml { get; set; } = string.Empty;
        public string cCreatedByUser { get; set; } = string.Empty;
        public string cCreatedByHost { get; set; } = string.Empty;
    }

    public class NotificationGetDto
    {
        public int nNotificationCode { get; set; }
        public string cPersonCode { get; set; } = string.Empty;
        public int nSmtpConfCode { get; set; }
        public string cSmtpConfCode { get; set; } = string.Empty;
        public List<string> cTo { get; set; } = [];
        public List<string> cToCC { get; set; } = [];
        public List<string> cToCCO { get; set; } = [];
        public string cDescription { get; set; } = string.Empty;
        public string cSubject { get; set; } = string.Empty;
        public string cBody { get; set; } = string.Empty;
        public string cBodyHtml { get; set; } = string.Empty;
        public DateTime dRegistrationDate { get; set; }
        public string cCreatedByUser { get; set; } = string.Empty;
        public string cCreatedByHost { get; set; } = string.Empty;
        public DateTime dUpdatedDate { get; set; }
        public string cUpdatedByUser { get; set; } = string.Empty;
        public string cUpdatedByHost { get; set; } = string.Empty;
    }
}
