namespace BusinessLedger.Domain.Models
{
    // Shared by the transaction list and the report aggregates so both apply the same scope.
    public class TransactionFilter
    {
        // null = every owner; only SuperAdmin requests may leave it null.
        public string? OwnerId { get; set; }
        public Guid? BusinessRecordId { get; set; }
        public IEnumerable<Guid>? BusinessRecordIds { get; set; }
        // true = only general transactions (no business record).
        public bool GeneralOnly { get; set; }
        public Guid? BusinessCategoryId { get; set; }
        public Guid? TransactionTypeId { get; set; }
        public Guid? TransactionCategoryId { get; set; }
        public Guid? TransactionStatusId { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public string? SearchPhrase { get; set; }
        // Transactions of soft-deleted business records are left out unless the caller asks for one record's own history.
        public bool IncludeInactiveRecords { get; set; }
    }
}
