namespace BusinessLedger.Application.Reports.Dtos
{
    // Recorded totals count settled and outstanding entries; cash totals count settled entries only. Excluded entries count in neither.
    public class LedgerSummaryDto
    {
        public decimal MoneyIn { get; set; }
        public decimal MoneyOut { get; set; }
        public decimal NetIncome => MoneyIn - MoneyOut;
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
        public decimal NetCash => CashIn - CashOut;
        public decimal PaidTotal => CashIn + CashOut;
        // Money In not yet received.
        public decimal Receivable { get; set; }
        // Money Out not yet paid.
        public decimal Payable { get; set; }
        public decimal Outstanding => Receivable + Payable;
        public decimal ExcludedTotal { get; set; }
        public int TransactionCount { get; set; }
        public int BusinessRecordCount { get; set; }
    }
}
