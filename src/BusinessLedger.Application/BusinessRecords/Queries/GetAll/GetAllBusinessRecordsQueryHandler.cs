using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.BusinessRecords.Dtos;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.BusinessRecords.Queries.GetAll
{
    public class GetAllBusinessRecordsQueryHandler(
        ILogger<GetAllBusinessRecordsQueryHandler> logger,
        IMapper mapper,
        IBusinessRecordsRepository repository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<GetAllBusinessRecordsQuery, IEnumerable<GetAllBusinessRecordsDto>>
    {
        public async Task<IEnumerable<GetAllBusinessRecordsDto>> Handle(GetAllBusinessRecordsQuery request, CancellationToken cancellationToken)
        {
            var ownerId = ledgerAuthorizationService.GetOwnerScope(request.OwnerId);
            var data = await repository.GetAllByOwnerAsync(ownerId);
            return mapper.Map<IEnumerable<GetAllBusinessRecordsDto>>(data);
        }
    }
}
