using System.Globalization;
using BusinessLedger.Application.Reports.Dtos;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Models;

namespace BusinessLedger.Application.Reports
{
    // The only place ledger money is added up, so the dashboard, record dashboards, ledger list and reports agree.
    // A status counts by its financial effect (its parent value), never by its name:
    //   SETTLED     -> cash actually received (Money In) or paid (Money Out)
    //   OUTSTANDING -> receivable (Money In) or payable (Money Out); recorded but not cash
    //   EXCLUDED    -> left out of every total
    // A status with no financial effect is treated as OUTSTANDING, so it is never shown as cash.
    public static class LedgerTotals
    {
        public static string EffectOf(TransactionAggregate row)
            => string.IsNullOrEmpty(row.FinancialEffectCode) ? FinancialEffectCodes.Outstanding : row.FinancialEffectCode;

        public static bool IsMoneyIn(TransactionAggregate row) => row.TransactionTypeCode == TransactionTypeCodes.MoneyIn;

        public static bool IsCounted(TransactionAggregate row) => EffectOf(row) != FinancialEffectCodes.Excluded;

        public static LedgerSummaryDto Summarize(IEnumerable<TransactionAggregate> rows)
        {
            var summary = new LedgerSummaryDto();

            foreach (var row in rows)
            {
                var effect = EffectOf(row);
                if (effect == FinancialEffectCodes.Excluded)
                {
                    summary.ExcludedTotal += row.Amount;
                    continue;
                }

                var settled = effect == FinancialEffectCodes.Settled;
                summary.TransactionCount += row.Count;

                if (IsMoneyIn(row))
                {
                    summary.MoneyIn += row.Amount;
                    if (settled) summary.CashIn += row.Amount;
                    else summary.Receivable += row.Amount;
                }
                else
                {
                    summary.MoneyOut += row.Amount;
                    if (settled) summary.CashOut += row.Amount;
                    else summary.Payable += row.Amount;
                }
            }

            return summary;
        }

        public static PeriodTotalsDto Period(IEnumerable<TransactionAggregate> rows, int year, int? month)
        {
            var summary = Summarize(rows);

            return new PeriodTotalsDto
            {
                Year = year,
                Month = month,
                Label = month == null ? year.ToString(CultureInfo.InvariantCulture) : CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(month.Value),
                MoneyIn = summary.MoneyIn,
                MoneyOut = summary.MoneyOut,
                NetIncome = summary.NetIncome,
                CashIn = summary.CashIn,
                CashOut = summary.CashOut,
                Outstanding = summary.Outstanding,
                TransactionCount = summary.TransactionCount
            };
        }
    }
}
