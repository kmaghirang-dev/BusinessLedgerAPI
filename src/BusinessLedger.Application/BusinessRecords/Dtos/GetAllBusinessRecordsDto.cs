namespace BusinessLedger.Application.BusinessRecords.Dtos
{
    public class GetAllBusinessRecordsDto
    {
        public Guid BusinessRecordId { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid BusinessCategoryId { get; set; }
        public string BusinessCategoryCode { get; set; } = string.Empty;
        public string BusinessCategoryDisplayValue { get; set; } = string.Empty;
        public string? Details { get; set; }
        public string OwnerId { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
        // Lifetime totals, filled by the paginated query from the shared report aggregates.
        public decimal MoneyIn { get; set; }
        public decimal MoneyOut { get; set; }
        public decimal NetIncome { get; set; }
        public decimal Outstanding { get; set; }
        public int TransactionCount { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string DateCreated { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public string DateUpdated { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
