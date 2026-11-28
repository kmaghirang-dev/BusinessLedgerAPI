namespace BusinessLedger.Application.BusinessRecords.Dtos
{
    public class GetByIdBusinessRecordDto
    {
        public Guid BusinessRecordId { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid BusinessCategoryId { get; set; }
        public string BusinessCategoryCode { get; set; } = string.Empty;
        public string BusinessCategoryDisplayValue { get; set; } = string.Empty;
        public string? Details { get; set; }
        public string OwnerId { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public string DateCreated { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public string DateUpdated { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
