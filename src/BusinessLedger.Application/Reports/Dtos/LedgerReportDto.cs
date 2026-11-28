namespace BusinessLedger.Application.Reports.Dtos
{
    public class LedgerReportDto
    {
        public int? Year { get; set; }
        public int? Month { get; set; }
        // Year shown by Monthly (the selected year, or the current one when none is selected).
        public int ChartYear { get; set; }
        // Totals for the selected year/month.
        public LedgerSummaryDto Summary { get; set; } = new LedgerSummaryDto();
        public List<StatusBreakdownDto> ByStatus { get; set; } = new List<StatusBreakdownDto>();
        public List<CategoryBreakdownDto> MoneyInByCategory { get; set; } = new List<CategoryBreakdownDto>();
        public List<CategoryBreakdownDto> MoneyOutByCategory { get; set; } = new List<CategoryBreakdownDto>();
        public List<RecordBreakdownDto> ByRecord { get; set; } = new List<RecordBreakdownDto>();
        // The 12 months of ChartYear and of the year before, for month-by-month comparison; they ignore the month filter.
        public List<PeriodTotalsDto> Monthly { get; set; } = new List<PeriodTotalsDto>();
        public List<PeriodTotalsDto> PreviousYearMonthly { get; set; } = new List<PeriodTotalsDto>();
        // One row per year with data; ignores the year and month filters.
        public List<PeriodTotalsDto> Yearly { get; set; } = new List<PeriodTotalsDto>();
    }
}
