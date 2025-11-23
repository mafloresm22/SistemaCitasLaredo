namespace NotiBridge.Entities.DTOs
{
    public class AccountTypeDto
    {
        public int nAccountTypeCode { get; set; }
        public string cDescription { get; set; } = string.Empty;
        public int nState { get; set; }
        public DateTime dRegistrationDate { get; set; }
        public string cCreatedByUser { get; set; } = string.Empty;
        public string cCreatedByHost { get; set; } = string.Empty;
        public DateTime dUpdatedDate { get; set; }
        public string cUpdatedByUser { get; set; } = string.Empty;
        public string cUpdatedByHost { get; set; } = string.Empty;
    }
    public class AccountTypeCreateDto
    {
        public string cDescription { get; set; } = string.Empty;
        public int nState { get; set; }
        public string cCreatedByUser { get; set; } = string.Empty;
        public string cCreatedByHost { get; set; } = string.Empty;
    }
    public class AccountTypeUpdateDto
    {
        public int nAccountTypeCode { get; set; }
        public string cDescription { get; set; } = string.Empty;
        public int nState { get; set; }
        public string cUpdatedByUser { get; set; } = string.Empty;
        public string cUpdatedByHost { get; set; } = string.Empty;
    }
    public class AccountTypeListItemsDto
    {
        public int nAccountTypeCode { get; set; }
        public string cDescription { get; set; } = string.Empty;
        public int nState { get; set; }
        public DateTime dRegistrationDate { get; set; }
        public string cCreatedByUser { get; set; } = string.Empty;
        public string cCreatedByHost { get; set; } = string.Empty;
        public DateTime dUpdatedDate { get; set; }
        public string cUpdatedByUser { get; set; } = string.Empty;
        public string cUpdatedByHost { get; set; } = string.Empty;
    }

}
