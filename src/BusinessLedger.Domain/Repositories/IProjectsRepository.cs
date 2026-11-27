using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Entities;

namespace BusinessLedger.Domain.Repositories
{
    public interface IProjectsRepository : IBaseRepository<Project>
    {
        Task<(IEnumerable<Project>, int)> GetAllMatchingAsync(string? searchPhrase, int pageSize, int pageNumber, string? sortBy, SortDirection? sortDirection);
    }
}
