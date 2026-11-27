using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Entities;

namespace BusinessLedger.Domain.Repositories
{
    public interface IMediaLibraryRepository : IBaseRepository<MediaLibrary>
    {
        Task<(IEnumerable<MediaLibrary>, int)> GetAllMatchingAsync(Guid? categoryId, string? searchPhrase, int pageSize, int pageNumber, string? sortBy, SortDirection? sortDirection);
    }
}
