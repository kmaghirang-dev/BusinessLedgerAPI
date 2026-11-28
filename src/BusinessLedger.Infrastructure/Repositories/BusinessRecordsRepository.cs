using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Entities;
using BusinessLedger.Domain.Repositories;
using BusinessLedger.Infrastructure.Persistence;

namespace BusinessLedger.Infrastructure.Repositories
{
    internal class BusinessRecordsRepository(MyApplicationDbContext dbContext)
        : BaseRepository<BusinessRecord>(dbContext), IBusinessRecordsRepository
    {
        public override async Task<BusinessRecord?> GetByIdAsync(Guid id)
        {
            var data = await DbContext.BusinessRecords
                .Include(x => x.BusinessCategory)
                .Include(x => x.Owner)
                .FirstOrDefaultAsync(x => x.BusinessRecordId == id);
            return data;
        }

        public async Task<IEnumerable<BusinessRecord>> GetAllByOwnerAsync(string? ownerId)
        {
            var data = await DbContext.BusinessRecords
                .Include(x => x.BusinessCategory)
                .Include(x => x.Owner)
                .Where(x => x.IsActive && (ownerId == null || x.OwnerId == ownerId))
                .OrderBy(x => x.Name)
                .ToListAsync();
            return data;
        }

        public async Task<(IEnumerable<BusinessRecord>, int)> GetAllMatchingAsync(string? ownerId, Guid? businessCategoryId, bool includeInactive, string? searchPhrase, int pageSize, int pageNumber, string? sortBy, SortDirection? sortDirection)
        {
            var searchPhraseLower = searchPhrase?.ToLower();

            var baseQuery = DbContext.BusinessRecords
                .Include(x => x.BusinessCategory)
                .Include(x => x.Owner)
                .Where(x =>
                    (includeInactive || x.IsActive == true) &&
                    (ownerId == null || x.OwnerId == ownerId) &&
                    (businessCategoryId == null || x.BusinessCategoryId == businessCategoryId) &&
                    (searchPhraseLower == null ||
                     (x.Name.ToLower().Contains(searchPhraseLower) ||
                      (x.Details != null && x.Details.ToLower().Contains(searchPhraseLower)))
                    )
                )
                .OrderBy(x => x.Name);

            var totalCount = await baseQuery.CountAsync();

            if (sortBy != null)
            {
                var columnSelector = new Dictionary<string, Expression<Func<BusinessRecord, object>>>
                {
                    { nameof(BusinessRecord.Name), r => r.Name },
                    { nameof(BusinessRecord.DateCreated), r => r.DateCreated }
                };

                var selectedColumn = columnSelector[sortBy];

                baseQuery = sortDirection == SortDirection.Ascending
                    ? baseQuery.OrderBy(selectedColumn)
                    : baseQuery.OrderByDescending(selectedColumn);
            }

            var data = await baseQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<int> CountAsync(string? ownerId, Guid? businessCategoryId)
            => await DbContext.BusinessRecords.CountAsync(x =>
                x.IsActive &&
                (ownerId == null || x.OwnerId == ownerId) &&
                (businessCategoryId == null || x.BusinessCategoryId == businessCategoryId));

        public async Task<bool> HasTransactionsAsync(Guid businessRecordId)
            => await DbContext.Transactions.AnyAsync(x => x.BusinessRecordId == businessRecordId);

        public async Task<bool> ExistsByNameAsync(string ownerId, string name, Guid? excludeBusinessRecordId)
            => await DbContext.BusinessRecords.AnyAsync(x =>
                x.OwnerId == ownerId &&
                x.Name == name &&
                (excludeBusinessRecordId == null || x.BusinessRecordId != excludeBusinessRecordId));
    }
}
