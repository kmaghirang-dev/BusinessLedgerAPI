using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Transactions.Commands.Create
{
    public class CreateTransactionCommandHandler(
        ILogger<CreateTransactionCommandHandler> logger,
        IMapper mapper,
        IUserContext userContext,
        ITransactionsRepository repository,
        IBusinessRecordsRepository recordsRepository,
        IDropDownCategoryRepository categoryRepository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<CreateTransactionCommand, Guid>
    {
        public async Task<Guid> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            await TransactionRules.EnsureValidDropDownsAsync(categoryRepository, request.TransactionTypeId, request.TransactionCategoryId, request.TransactionStatusId);

            var ownerId = currentUser.Id;
            if (request.BusinessRecordId is Guid businessRecordId)
            {
                var record = await TransactionRules.GetAccessibleRecordAsync(recordsRepository, ledgerAuthorizationService, businessRecordId);
                ownerId = record.OwnerId;
            }

            var transaction = mapper.Map<Domain.Entities.Transaction>(request);
            transaction.OwnerId = ownerId;
            transaction.CreatedBy = currentUser.UserName;
            transaction.UpdatedBy = currentUser.UserName;

            var id = await repository.CreateAsync(transaction);
            return id;
        }
    }
}
