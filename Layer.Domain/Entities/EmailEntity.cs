namespace NotiBridge.Entities.Model
{
    public class EmailEntity
    {
        public int nEmailCode { get; set; }
        public int nNotificationCode { get; set; }
        public string cToEmail { get; set; } = string.Empty;
        public string cTypeRecipient { get; set; } = string.Empty;
        public DateTime dRegistrationDate { get; set; }
    }
}
