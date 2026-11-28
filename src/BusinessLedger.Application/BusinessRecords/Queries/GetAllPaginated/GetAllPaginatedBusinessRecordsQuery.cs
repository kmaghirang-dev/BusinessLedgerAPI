using MediatR;
using BusinessLedger.Application.BusinessRecords.Dtos;
using BusinessLedger.Application.Common;

namespace BusinessLedger.Application.BusinessRecords.Queries.GetAllPaginated
{
    public class GetAllPaginatedBusinessRecordsQuery : IRequest<PagedResult<GetAllBusinessRecordsDto>>
    {
        public string? SearchPhrase { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SortBy { get; set; }
        public SortDirection SortDirection { get; set; }
        public Guid? BusinessCategoryId { get; set; }
        // true = also list soft-deleted records, so they can be restored.
        public bool IncludeInactive { get; set; }
        // SuperAdmin only: limit to one owner; ignored for everyone else.
        public string? OwnerId { get; set; }
    }
}
