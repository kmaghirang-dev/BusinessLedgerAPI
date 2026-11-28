using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Transactions.Dtos;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Transactions.Queries.GetById
{
    public class GetByIdTransactionQueryHandler(
        ILogger<GetByIdTransactionQueryHandler> logger,
        IMapper mapper,
        ITransactionsRepository repository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<GetByIdTransactionQuery, GetByIdTransactionDto>
    {
        public async Task<GetByIdTransactionDto> Handle(GetByIdTransactionQuery request, CancellationToken cancellationToken)
        {
            var id = request.Id;
            var data = await repository.GetByIdAsync(id);

            if (data == null || !data.IsActive || !ledgerAuthorizationService.CanAccess(data.OwnerId))
                throw new NotFoundException(nameof(Transactions), id.ToString());

            return mapper.Map<GetByIdTransactionDto>(data);
        }
    }
}
