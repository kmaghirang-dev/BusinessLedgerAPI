using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.DropDownDetails.Dtos;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.DropDownDetails.Queries.GetAllByCategoryValue
{
    public class GetDropDownDetailsByCategoryValueQueryHandler(ILogger<GetDropDownDetailsByCategoryValueQueryHandler> logger, IMapper mapper, IDropDownCategoryRepository repository) : IRequestHandler<GetDropDownDetailsByCategoryValueQuery, IEnumerable<GetAllDropDownDetailsDto>>
    {
        public async Task<IEnumerable<GetAllDropDownDetailsDto>> Handle(GetDropDownDetailsByCategoryValueQuery request, CancellationToken cancellationToken)
        {
            var value = request.Value;
            var data = await repository.GetByValueAsync(value);
            if (data == null || !data.IsActive) throw new NotFoundException(nameof(DropDownCategory), value);

            var detailsList = data.DropDownDetails?
                .Where(x => x.IsActive && (request.ParentDropDownDetailId == null || x.ParentDropDownDetailId == request.ParentDropDownDetailId))
                .ToList();

            var result = mapper.Map<IEnumerable<GetAllDropDownDetailsDto>>(detailsList);

            return result;
        }
    }
}
