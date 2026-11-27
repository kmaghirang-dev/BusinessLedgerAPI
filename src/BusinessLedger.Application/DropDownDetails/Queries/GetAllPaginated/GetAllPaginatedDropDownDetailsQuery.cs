using MediatR;
using BusinessLedger.Application.Common;
using BusinessLedger.Application.DropDownDetails.Dtos;

namespace BusinessLedger.Application.DropDownDetails.Queries.GetAllPaginated
{
    public class GetAllPaginatedDropDownDetailsQuery : IRequest<PagedResult<GetAllDropDownDetailsDto>>
    {
        public Guid DropDownCategoryId { get; set; }
        public string? SearchPhrase { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SortBy { get; set; }
        public SortDirection SortDirection { get; set; }
    }
}
