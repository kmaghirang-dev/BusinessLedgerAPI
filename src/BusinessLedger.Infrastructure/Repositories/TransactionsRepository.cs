using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Entities;
using BusinessLedger.Domain.Models;
using BusinessLedger.Domain.Repositories;
using BusinessLedger.Infrastructure.Persistence;

namespace BusinessLedger.Infrastructure.Repositories
{
    internal class TransactionsRepository(MyApplicationDbContext dbContext)
        : BaseRepository<Transaction>(dbContext), ITransactionsRepository
    {
        public override async Task<Transaction?> GetByIdAsync(Guid id)
        {
            var data = await WithDetails(DbContext.Transactions)
                .FirstOrDefaultAsync(x => x.TransactionId == id);
            return data;
        }

        public async Task<(IEnumerable<Transaction>, int)> GetAllMatchingAsync(TransactionFilter filter, int pageSize, int pageNumber, string? sortBy, SortDirection? sortDirection)
        {
            var baseQuery = WithDetails(ApplyFilter(DbContext.Transactions, filter))
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.DateCreated);

            var totalCount = await baseQuery.CountAsync();

            if (sortBy != null)
            {
                var columnSelector = new Dictionary<string, Expression<Func<Transaction, object>>>
                {
                    { nameof(Transaction.TransactionDate), r => r.TransactionDate },
                    { nameof(Transaction.Amount), r => r.Amount }
                };

                var selectedColumn = columnSelector[sortBy];

                baseQuery = sortDirection == SortDirection.Ascending
                    ? baseQuery.OrderBy(selectedColumn).ThenBy(x => x.DateCreated)
                    : baseQuery.OrderByDescending(selectedColumn).ThenByDescending(x => x.DateCreated);
            }

            var data = await baseQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<IEnumerable<TransactionAggregate>> GetAggregatesAsync(TransactionFilter filter)
        {
            var data = await ApplyFilter(DbContext.Transactions, filter)
                .GroupBy(x => new
                {
                    x.TransactionDate.Year,
                    x.TransactionDate.Month,
                    x.BusinessRecordId,
                    TransactionTypeCode = x.TransactionType!.Code,
                    x.TransactionCategoryId,
                    x.TransactionStatusId,
                    FinancialEffectCode = x.TransactionStatus!.ParentDropDownDetail!.Code
                })
                .Select(g => new TransactionAggregate
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    BusinessRecordId = g.Key.BusinessRecordId,
                    TransactionTypeCode = g.Key.TransactionTypeCode,
                    TransactionCategoryId = g.Key.TransactionCategoryId,
                    TransactionStatusId = g.Key.TransactionStatusId,
                    FinancialEffectCode = g.Key.FinancialEffectCode ?? string.Empty,
                    Amount = g.Sum(x => x.Amount),
                    Count = g.Count()
                })
                .ToListAsync();

            return data;
        }

        private static IQueryable<Transaction> WithDetails(IQueryable<Transaction> query)
            => query
                .Include(x => x.Owner)
                .Include(x => x.BusinessRecord)
                .Include(x => x.TransactionType)
                .Include(x => x.TransactionCategory)
                .Include(x => x.TransactionStatus)
                    .ThenInclude(x => x!.ParentDropDownDetail);

        private static IQueryable<Transaction> ApplyFilter(IQueryable<Transaction> query, TransactionFilter filter)
        {
            var searchPhraseLower = filter.SearchPhrase?.ToLower();
            var recordIds = filter.BusinessRecordIds?.ToList();

            return query.Where(x =>
                x.IsActive &&
                (filter.OwnerId == null || x.OwnerId == filter.OwnerId) &&
                (filter.BusinessRecordId == null || x.BusinessRecordId == filter.BusinessRecordId) &&
                (recordIds == null || (x.BusinessRecordId != null && recordIds.Contains(x.BusinessRecordId.Value))) &&
                (!filter.GeneralOnly || x.BusinessRecordId == null) &&
                (filter.IncludeInactiveRecords || x.BusinessRecordId == null || x.BusinessRecord!.IsActive) &&
                (filter.BusinessCategoryId == null || (x.BusinessRecord != null && x.BusinessRecord.BusinessCategoryId == filter.BusinessCategoryId)) &&
                (filter.TransactionTypeId == null || x.TransactionTypeId == filter.TransactionTypeId) &&
                (filter.TransactionCategoryId == null || x.TransactionCategoryId == filter.TransactionCategoryId) &&
                (filter.TransactionStatusId == null || x.TransactionStatusId == filter.TransactionStatusId) &&
                (filter.Year == null || x.TransactionDate.Year == filter.Year) &&
                (filter.Month == null || x.TransactionDate.Month == filter.Month) &&
                (searchPhraseLower == null ||
                 (x.Remarks != null && x.Remarks.ToLower().Contains(searchPhraseLower)) ||
                 x.TransactionCategory!.DisplayValue.ToLower().Contains(searchPhraseLower) ||
                 (x.BusinessRecord != null && x.BusinessRecord.Name.ToLower().Contains(searchPhraseLower))));
        }
    }
}
