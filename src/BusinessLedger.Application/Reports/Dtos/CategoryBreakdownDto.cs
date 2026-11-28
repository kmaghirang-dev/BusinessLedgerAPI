namespace BusinessLedger.Application.Reports.Dtos
{
    public class CategoryBreakdownDto
    {
        public Guid TransactionCategoryId { get; set; }
        public string DisplayValue { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Settled { get; set; }
        public decimal Outstanding { get; set; }
        public int TransactionCount { get; set; }
    }
}
