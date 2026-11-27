using BusinessLedger.Domain.Entities;
using BusinessLedger.Domain.Repositories;
using BusinessLedger.Infrastructure.Persistence;

namespace BusinessLedger.Infrastructure.Repositories
{
    internal class ErrorLogRepository(MyApplicationDbContext dbContext) : IErrorLogRepository
    {
        public async Task<Guid> CreateAsync(ErrorLog entity)
        {
            // Discard entities left tracked by the failed request so they are not saved again with the log.
            dbContext.ChangeTracker.Clear();
            dbContext.ErrorLogs.Add(entity);
            await dbContext.SaveChangesAsync();
            return entity.ErrorLogId;
        }
    }
}
