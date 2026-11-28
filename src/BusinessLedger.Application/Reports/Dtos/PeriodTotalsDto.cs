namespace BusinessLedger.Application.Reports.Dtos
{
    public class PeriodTotalsDto
    {
        public int Year { get; set; }
        // null for a whole-year row.
        public int? Month { get; set; }
        public string Label { get; set; } = string.Empty;
        public decimal MoneyIn { get; set; }
        public decimal MoneyOut { get; set; }
        public decimal NetIncome { get; set; }
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
        public decimal Outstanding { get; set; }
        public int TransactionCount { get; set; }
    }
}
