namespace BusinessLedger.Domain.Models
{
    // One SQL GROUP BY row; every report is composed from these so all pages share the same totals.
    public class TransactionAggregate
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public Guid? BusinessRecordId { get; set; }
        public string TransactionTypeCode { get; set; } = string.Empty;
        public Guid TransactionCategoryId { get; set; }
        public Guid TransactionStatusId { get; set; }
        public string FinancialEffectCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }
}
