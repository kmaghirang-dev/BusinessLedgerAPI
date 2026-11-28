using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Common;
using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.BusinessRecords.Commands.Update
{
    public class UpdateBusinessRecordCommandHandler(
        ILogger<UpdateBusinessRecordCommandHandler> logger,
        IMapper mapper,
        IUserContext userContext,
        IBusinessRecordsRepository repository,
        IDropDownCategoryRepository categoryRepository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<UpdateBusinessRecordCommand>
    {
        public async Task Handle(UpdateBusinessRecordCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            var id = request.BusinessRecordId;
            var data = await repository.GetByIdAsync(id);

            // Records of other users are reported as missing, so their existence is not revealed.
            if (data == null || !ledgerAuthorizationService.CanAccess(data.OwnerId))
                throw new NotFoundException(nameof(BusinessRecords), id.ToString());

            await LedgerDropDowns.GetActiveDetailAsync(categoryRepository, DropDownCategoryValues.BusinessCategory, request.BusinessCategoryId, "category");

            var name = request.Name.Trim();
            if (await repository.ExistsByNameAsync(data.OwnerId, name, id))
                throw new BadRequestException($"A business record named {name} already exists.");

            mapper.Map(request, data);
            data.Name = name;
            data.UpdatedBy = currentUser.UserName;

            await repository.SaveChanges();
        }
    }
}
