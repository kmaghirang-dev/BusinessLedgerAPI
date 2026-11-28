namespace BusinessLedger.Application.Transactions.Dtos
{
    public class GetAllTransactionsDto
    {
        public Guid TransactionId { get; set; }
        public string OwnerId { get; set; } = string.Empty;
        public string? OwnerEmail { get; set; }
        public Guid? BusinessRecordId { get; set; }
        public string? BusinessRecordName { get; set; }
        public Guid TransactionTypeId { get; set; }
        public string? TransactionTypeCode { get; set; }
        public string? TransactionTypeDisplayValue { get; set; }
        public Guid TransactionCategoryId { get; set; }
        public string? TransactionCategoryDisplayValue { get; set; }
        public Guid TransactionStatusId { get; set; }
        public string? TransactionStatusCode { get; set; }
        public string? TransactionStatusDisplayValue { get; set; }
        public string FinancialEffectCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TransactionDate { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string DateCreated { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public string DateUpdated { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
