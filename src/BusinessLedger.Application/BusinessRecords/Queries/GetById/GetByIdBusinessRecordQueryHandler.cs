using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.BusinessRecords.Dtos;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.BusinessRecords.Queries.GetById
{
    public class GetByIdBusinessRecordQueryHandler(
        ILogger<GetByIdBusinessRecordQueryHandler> logger,
        IMapper mapper,
        IBusinessRecordsRepository repository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<GetByIdBusinessRecordQuery, GetByIdBusinessRecordDto>
    {
        public async Task<GetByIdBusinessRecordDto> Handle(GetByIdBusinessRecordQuery request, CancellationToken cancellationToken)
        {
            var id = request.Id;
            var data = await repository.GetByIdAsync(id);

            if (data == null || !ledgerAuthorizationService.CanAccess(data.OwnerId))
                throw new NotFoundException(nameof(BusinessRecords), id.ToString());

            return mapper.Map<GetByIdBusinessRecordDto>(data);
        }
    }
}
