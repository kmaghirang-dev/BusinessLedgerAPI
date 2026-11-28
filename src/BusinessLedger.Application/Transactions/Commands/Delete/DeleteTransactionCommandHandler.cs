using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Transactions.Commands.Delete
{
    // Soft delete: the row stays in the database with IsActive = false and drops out of every list and total.
    public class DeleteTransactionCommandHandler(
        ILogger<DeleteTransactionCommandHandler> logger,
        IUserContext userContext,
        ITransactionsRepository repository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<DeleteTransactionCommand>
    {
        public async Task Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            var id = request.Id;
            var data = await repository.GetByIdAsync(id);

            if (data == null || !data.IsActive || !ledgerAuthorizationService.CanAccess(data.OwnerId))
                throw new NotFoundException(nameof(Transactions), id.ToString());

            data.IsActive = false;
            data.UpdatedBy = currentUser.UserName;
            data.DateUpdated = DateTime.Now;

            await repository.SaveChanges();
        }
    }
}
