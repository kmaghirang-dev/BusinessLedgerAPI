using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Entities;
using BusinessLedger.Domain.Models;

namespace BusinessLedger.Domain.Repositories
{
    public interface ITransactionsRepository : IBaseRepository<Transaction>
    {
        Task<(IEnumerable<Transaction>, int)> GetAllMatchingAsync(TransactionFilter filter, int pageSize, int pageNumber, string? sortBy, SortDirection? sortDirection);
        Task<IEnumerable<TransactionAggregate>> GetAggregatesAsync(TransactionFilter filter);
    }
}
