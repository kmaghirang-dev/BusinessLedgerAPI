using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Common;
using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.BusinessRecords.Commands.Create
{
    public class CreateBusinessRecordCommandHandler(
        ILogger<CreateBusinessRecordCommandHandler> logger,
        IMapper mapper,
        IUserContext userContext,
        IBusinessRecordsRepository repository,
        IDropDownCategoryRepository categoryRepository) : IRequestHandler<CreateBusinessRecordCommand, Guid>
    {
        public async Task<Guid> Handle(CreateBusinessRecordCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            await LedgerDropDowns.GetActiveDetailAsync(categoryRepository, DropDownCategoryValues.BusinessCategory, request.BusinessCategoryId, "category");

            var name = request.Name.Trim();
            if (await repository.ExistsByNameAsync(currentUser.Id, name, null))
                throw new BadRequestException($"You already have a business record named {name}.");

            var businessRecord = mapper.Map<Domain.Entities.BusinessRecord>(request);
            businessRecord.Name = name;
            businessRecord.OwnerId = currentUser.Id;
            businessRecord.CreatedBy = currentUser.UserName;
            businessRecord.UpdatedBy = currentUser.UserName;

            var id = await repository.CreateAsync(businessRecord);
            return id;
        }
    }
}
