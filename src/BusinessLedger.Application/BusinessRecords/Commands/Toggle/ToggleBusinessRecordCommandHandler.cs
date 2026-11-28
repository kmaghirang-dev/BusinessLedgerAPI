using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.BusinessRecords.Commands.Toggle
{
    public class ToggleBusinessRecordCommandHandler(
        ILogger<ToggleBusinessRecordCommandHandler> logger,
        IMapper mapper,
        IUserContext userContext,
        IBusinessRecordsRepository repository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<ToggleBusinessRecordCommand>
    {
        public async Task Handle(ToggleBusinessRecordCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            var id = request.BusinessRecordId;
            var data = await repository.GetByIdAsync(id);

            if (data == null || !ledgerAuthorizationService.CanAccess(data.OwnerId))
                throw new NotFoundException(nameof(BusinessRecords), id.ToString());

            mapper.Map(request, data);
            data.UpdatedBy = currentUser.UserName;

            await repository.SaveChanges();
        }
    }
}
