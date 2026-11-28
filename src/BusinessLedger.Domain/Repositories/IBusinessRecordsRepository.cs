using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Entities;

namespace BusinessLedger.Domain.Repositories
{
    public interface IBusinessRecordsRepository : IBaseRepository<BusinessRecord>
    {
        Task<IEnumerable<BusinessRecord>> GetAllByOwnerAsync(string? ownerId);
        Task<(IEnumerable<BusinessRecord>, int)> GetAllMatchingAsync(string? ownerId, Guid? businessCategoryId, bool includeInactive, string? searchPhrase, int pageSize, int pageNumber, string? sortBy, SortDirection? sortDirection);
        Task<int> CountAsync(string? ownerId, Guid? businessCategoryId);
        Task<bool> HasTransactionsAsync(Guid businessRecordId);
        Task<bool> ExistsByNameAsync(string ownerId, string name, Guid? excludeBusinessRecordId);
    }
}
