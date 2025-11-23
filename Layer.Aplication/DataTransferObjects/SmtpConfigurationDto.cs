namespace NotiBridge.Entities.DTOs
{
    public class SmtpConfigurationDto
    {
        public int nSmtpConfCode { get; set; }
        public int nAccountTypeCode { get; set; }
        public string cDescription { get; set; } = string.Empty;
        public string cHost { get; set; } = string.Empty;
        public int nPort { get; set; }
        public bool bUseSsl { get; set; }
        public string cUser { get; set; } = string.Empty;
        public string cPassword { get; set; } = string.Empty;
        public string cFromDisplayName { get; set; } = string.Empty;
        public string cFromEmail { get; set; } = string.Empty;
        public bool bIsActive { get; set; }
        public int nDailyLimit { get; set; }
        public DateTime dRegistrationDate { get; set; }
        public string cCreatedByUser { get; set; } = string.Empty;
        public string cCreatedByHost { get; set; } = string.Empty;
        public DateTime dUpdatedDate { get; set; }
        public string cUpdatedByUser { get; set; } = string.Empty;
        public string cUpdatedByHost { get; set; } = string.Empty;
    }

    public class SmtpConfigurationCreateDto
    {
        public int nAccountTypeCode { get; set; }
        public string cDescription { get; set; } = string.Empty;
        public string cHost { get; set; } = string.Empty;
        public int nPort { get; set; }
        public bool bUseSsl { get; set; }
        public string cUser { get; set; } = string.Empty;
        public string cPassword { get; set; } = string.Empty;
        public string cFromDisplayName { get; set; } = string.Empty;
        public string cFromEmail { get; set; } = string.Empty;
        public bool bIsActive { get; set; }
        public int nDailyLimit { get; set; }
        public string cCreatedByUser { get; set; } = string.Empty;
        public string cCreatedByHost { get; set; } = string.Empty;
    }

    public class SmtpConfigurationUpdateDto
    {
        public int nSmtpConfCode { get; set; }
        public int nAccountTypeCode { get; set; }
        public string cDescription { get; set; } = string.Empty;
        public string cHost { get; set; } = string.Empty;
        public int nPort { get; set; }
        public bool bUseSsl { get; set; }
        public string cUser { get; set; } = string.Empty;
        public string cPassword { get; set; } = string.Empty;
        public string cFromDisplayName { get; set; } = string.Empty;
        public string cFromEmail { get; set; } = string.Empty;
        public bool bIsActive { get; set; }
        public int nDailyLimit { get; set; }
        public string cUpdatedByUser { get; set; } = string.Empty;
        public string cUpdatedByHost { get; set; } = string.Empty;
    }

    public class SmtpConfigurationExtendListItemsDto
    {
        public int nSmtpConfCode { get; set; }
        public int nAccountTypeCode { get; set; }
        public string cAccountTypeCode { get; set; } = string.Empty;
        public string cNombreJuridico { get; set; } = string.Empty;
        public string cDescription { get; set; } = string.Empty;
        public string cHost { get; set; } = string.Empty;
        public int nPort { get; set; }
        public bool bUseSsl { get; set; }
        public string cUser { get; set; } = string.Empty;
        public string cPassword { get; set; } = string.Empty;
        public string cFromDisplayName { get; set; } = string.Empty;
        public string cFromEmail { get; set; } = string.Empty;
        public bool bIsActive { get; set; }
        public int nDailyLimit { get; set; }
        public DateTime dRegistrationDate { get; set; }
        public string cCreatedByUser { get; set; } = string.Empty;
        public string cCreatedByHost { get; set; } = string.Empty;
        public DateTime dUpdatedDate { get; set; }
        public string cUpdatedByUser { get; set; } = string.Empty;
        public string cUpdatedByHost { get; set; } = string.Empty;
    }
}
