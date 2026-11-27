using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Common;
using BusinessLedger.Application.DropDownDetails.Dtos;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.DropDownDetails.Queries.GetAllPaginated
{
    public class GetAllPaginatedDropDownDetailsQueryHandler(ILogger<GetAllPaginatedDropDownDetailsQueryHandler> logger, IMapper mapper, IDropDownDetailsRepository repository) : IRequestHandler<GetAllPaginatedDropDownDetailsQuery, PagedResult<GetAllDropDownDetailsDto>>
    {
        public async Task<PagedResult<GetAllDropDownDetailsDto>> Handle(GetAllPaginatedDropDownDetailsQuery request, CancellationToken cancellationToken)
        {
            var searchPhraseLower = request.SearchPhrase?.ToLower();

            var (data, totalCount) = await repository.GetAllMatchingAsync(
                request.DropDownCategoryId,
                searchPhraseLower,
                request.PageSize,
                request.PageNumber,
                request.SortBy,
                request.SortDirection);

            var resultDto = mapper.Map<IEnumerable<GetAllDropDownDetailsDto>>(data);

            var result = new PagedResult<GetAllDropDownDetailsDto>(resultDto, totalCount, request.PageSize, request.PageNumber);

            return result;
        }
    }
}
