using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Reports.Dtos;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Models;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Reports.Queries.GetLedgerReport
{
    public class GetLedgerReportQueryHandler(
        ILogger<GetLedgerReportQueryHandler> logger,
        ITransactionsRepository transactionsRepository,
        IBusinessRecordsRepository recordsRepository,
        IDropDownCategoryRepository categoryRepository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<GetLedgerReportQuery, LedgerReportDto>
    {
        public async Task<LedgerReportDto> Handle(GetLedgerReportQuery request, CancellationToken cancellationToken)
        {
            var ownerId = ledgerAuthorizationService.GetOwnerScope(request.OwnerId);

            if (request.BusinessRecordId is Guid businessRecordId)
            {
                var record = await recordsRepository.GetByIdAsync(businessRecordId);
                if (record == null || !ledgerAuthorizationService.CanAccess(record.OwnerId))
                    throw new NotFoundException("BusinessRecord", businessRecordId.ToString());
            }

            // Every year is loaded once (one grouped query); the period, monthly and yearly views are sliced from it.
            var rows = (await transactionsRepository.GetAggregatesAsync(new TransactionFilter
            {
                OwnerId = ownerId,
                BusinessRecordId = request.BusinessRecordId,
                GeneralOnly = request.GeneralOnly,
                BusinessCategoryId = request.BusinessCategoryId,
                TransactionTypeId = request.TransactionTypeId,
                TransactionCategoryId = request.TransactionCategoryId,
                TransactionStatusId = request.TransactionStatusId,
                IncludeInactiveRecords = request.BusinessRecordId != null
            })).ToList();

            var periodRows = rows
                .Where(x => (request.Year == null || x.Year == request.Year) && (request.Year == null || request.Month == null || x.Month == request.Month))
                .ToList();

            var chartYear = request.Year ?? DateTime.Now.Year;

            var categories = (await categoryRepository.GetByValueAsync(DropDownCategoryValues.TransactionCategory))?.DropDownDetails ?? new List<Domain.Entities.DropDownDetail>();
            var statuses = (await categoryRepository.GetByValueAsync(DropDownCategoryValues.TransactionStatus))?.DropDownDetails ?? new List<Domain.Entities.DropDownDetail>();
            var effects = (await categoryRepository.GetByValueAsync(DropDownCategoryValues.FinancialEffect))?.DropDownDetails ?? new List<Domain.Entities.DropDownDetail>();
            var records = (await recordsRepository.GetAllByOwnerAsync(ownerId)).ToList();

            var report = new LedgerReportDto
            {
                Year = request.Year,
                Month = request.Year == null ? null : request.Month,
                ChartYear = chartYear,
                Summary = LedgerTotals.Summarize(periodRows)
            };

            report.Summary.BusinessRecordCount = request.BusinessRecordId != null
                ? 1
                : request.GeneralOnly ? 0 : await recordsRepository.CountAsync(ownerId, request.BusinessCategoryId);

            report.ByStatus = statuses
                .Where(s => s.IsActive || periodRows.Any(x => x.TransactionStatusId == s.DropDownDetailId))
                .OrderBy(s => s.DateCreated)
                .Select(s =>
                {
                    var statusRows = periodRows.Where(x => x.TransactionStatusId == s.DropDownDetailId).ToList();
                    var moneyIn = statusRows.Where(LedgerTotals.IsMoneyIn).Sum(x => x.Amount);
                    var moneyOut = statusRows.Where(x => !LedgerTotals.IsMoneyIn(x)).Sum(x => x.Amount);
                    return new StatusBreakdownDto
                    {
                        TransactionStatusId = s.DropDownDetailId,
                        Code = s.Code,
                        DisplayValue = s.DisplayValue,
                        FinancialEffectCode = effects.FirstOrDefault(e => e.DropDownDetailId == s.ParentDropDownDetailId)?.Code ?? FinancialEffectCodes.Outstanding,
                        MoneyIn = moneyIn,
                        MoneyOut = moneyOut,
                        Total = moneyIn + moneyOut,
                        TransactionCount = statusRows.Sum(x => x.Count)
                    };
                })
                .ToList();

            report.MoneyInByCategory = ByCategory(periodRows.Where(LedgerTotals.IsMoneyIn), categories);
            report.MoneyOutByCategory = ByCategory(periodRows.Where(x => !LedgerTotals.IsMoneyIn(x)), categories);

            report.ByRecord = periodRows
                .Where(LedgerTotals.IsCounted)
                .GroupBy(x => x.BusinessRecordId)
                .Select(g =>
                {
                    var summary = LedgerTotals.Summarize(g);
                    var record = records.FirstOrDefault(r => r.BusinessRecordId == g.Key);
                    return new RecordBreakdownDto
                    {
                        BusinessRecordId = g.Key,
                        Name = g.Key == null ? "General transactions" : record?.Name ?? "Inactive record",
                        BusinessCategoryDisplayValue = g.Key == null ? "General" : record?.BusinessCategory?.DisplayValue ?? string.Empty,
                        MoneyIn = summary.MoneyIn,
                        MoneyOut = summary.MoneyOut,
                        NetIncome = summary.NetIncome,
                        Outstanding = summary.Outstanding,
                        TransactionCount = summary.TransactionCount
                    };
                })
                .OrderByDescending(x => x.NetIncome)
                .ToList();

            report.Monthly = Enumerable.Range(1, 12)
                .Select(m => LedgerTotals.Period(rows.Where(x => x.Year == chartYear && x.Month == m), chartYear, m))
                .ToList();

            report.PreviousYearMonthly = Enumerable.Range(1, 12)
                .Select(m => LedgerTotals.Period(rows.Where(x => x.Year == chartYear - 1 && x.Month == m), chartYear - 1, m))
                .ToList();

            report.Yearly = rows
                .Select(x => x.Year)
                .Append(chartYear)
                .Distinct()
                .OrderBy(y => y)
                .Select(y => LedgerTotals.Period(rows.Where(x => x.Year == y), y, null))
                .ToList();

            return report;
        }

        private static List<CategoryBreakdownDto> ByCategory(IEnumerable<TransactionAggregate> rows, List<Domain.Entities.DropDownDetail> categories)
            => rows
                .Where(LedgerTotals.IsCounted)
                .GroupBy(x => x.TransactionCategoryId)
                .Select(g => new CategoryBreakdownDto
                {
                    TransactionCategoryId = g.Key,
                    DisplayValue = categories.FirstOrDefault(c => c.DropDownDetailId == g.Key)?.DisplayValue ?? "Unknown",
                    Amount = g.Sum(x => x.Amount),
                    Settled = g.Where(x => LedgerTotals.EffectOf(x) == FinancialEffectCodes.Settled).Sum(x => x.Amount),
                    Outstanding = g.Where(x => LedgerTotals.EffectOf(x) != FinancialEffectCodes.Settled).Sum(x => x.Amount),
                    TransactionCount = g.Sum(x => x.Count)
                })
                .OrderByDescending(x => x.Amount)
                .ToList();
    }
}
