namespace BusinessLedger.Application.Reports.Dtos
{
    public class StatusBreakdownDto
    {
        public Guid TransactionStatusId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string DisplayValue { get; set; } = string.Empty;
        public string FinancialEffectCode { get; set; } = string.Empty;
        public decimal MoneyIn { get; set; }
        public decimal MoneyOut { get; set; }
        public decimal Total { get; set; }
        public int TransactionCount { get; set; }
    }
}
