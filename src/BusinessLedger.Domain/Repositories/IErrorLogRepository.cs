using BusinessLedger.Domain.Entities;

namespace BusinessLedger.Domain.Repositories
{
    public interface IErrorLogRepository
    {
        Task<Guid> CreateAsync(ErrorLog entity);
    }
}
