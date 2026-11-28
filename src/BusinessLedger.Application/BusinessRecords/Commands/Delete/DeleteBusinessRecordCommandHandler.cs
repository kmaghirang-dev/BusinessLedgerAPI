using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.BusinessRecords.Commands.Delete
{
    // Soft delete: the record and its transactions stay in the database; toggling it active again restores it.
    public class DeleteBusinessRecordCommandHandler(
        ILogger<DeleteBusinessRecordCommandHandler> logger,
        IUserContext userContext,
        IBusinessRecordsRepository repository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<DeleteBusinessRecordCommand>
    {
        public async Task Handle(DeleteBusinessRecordCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            var id = request.Id;
            var data = await repository.GetByIdAsync(id);

            if (data == null || !ledgerAuthorizationService.CanAccess(data.OwnerId))
                throw new NotFoundException(nameof(BusinessRecords), id.ToString());

            data.IsActive = false;
            data.UpdatedBy = currentUser.UserName;
            data.DateUpdated = DateTime.Now;

            await repository.SaveChanges();
        }
    }
}
