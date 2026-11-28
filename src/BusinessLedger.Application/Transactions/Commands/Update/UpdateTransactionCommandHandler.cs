using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Transactions.Commands.Update
{
    public class UpdateTransactionCommandHandler(
        ILogger<UpdateTransactionCommandHandler> logger,
        IMapper mapper,
        IUserContext userContext,
        ITransactionsRepository repository,
        IBusinessRecordsRepository recordsRepository,
        IDropDownCategoryRepository categoryRepository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<UpdateTransactionCommand>
    {
        public async Task Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            var id = request.TransactionId;
            var data = await repository.GetByIdAsync(id);

            if (data == null || !data.IsActive || !ledgerAuthorizationService.CanAccess(data.OwnerId))
                throw new NotFoundException(nameof(Transactions), id.ToString());

            await TransactionRules.EnsureValidDropDownsAsync(categoryRepository, request.TransactionTypeId, request.TransactionCategoryId, request.TransactionStatusId);

            if (request.BusinessRecordId is Guid businessRecordId && businessRecordId != data.BusinessRecordId)
            {
                var record = await TransactionRules.GetAccessibleRecordAsync(recordsRepository, ledgerAuthorizationService, businessRecordId);
                if (record.OwnerId != data.OwnerId)
                    throw new BadRequestException($"{record.Name} belongs to a different user than this transaction.");
            }

            mapper.Map(request, data);
            data.UpdatedBy = currentUser.UserName;

            await repository.SaveChanges();
        }
    }
}
