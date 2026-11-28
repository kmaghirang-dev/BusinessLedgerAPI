namespace BusinessLedger.Application.Reports.Dtos
{
    public class RecordBreakdownDto
    {
        // null = general transactions.
        public Guid? BusinessRecordId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string BusinessCategoryDisplayValue { get; set; } = string.Empty;
        public decimal MoneyIn { get; set; }
        public decimal MoneyOut { get; set; }
        public decimal NetIncome { get; set; }
        public decimal Outstanding { get; set; }
        public int TransactionCount { get; set; }
    }
}
