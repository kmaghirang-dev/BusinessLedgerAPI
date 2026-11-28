using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.DropDownCategory.Commands.Delete
{
    public class DeleteDropDownCategoryCommandHandler(ILogger<DeleteDropDownCategoryCommandHandler> logger, IMapper mapper, IDropDownCategoryRepository repository) : IRequestHandler<DeleteDropDownCategoryCommand>
    {
        public async Task Handle(DeleteDropDownCategoryCommand request, CancellationToken cancellationToken)
        {
            var id = request.Id;
            var data = await repository.GetByIdAsync(id) ??
                       throw new NotFoundException(nameof(DropDownCategory), id.ToString());

            if (DropDownCategoryValues.SystemCategories.Contains(data.Value))
                throw new BadRequestException($"{data.Value} is a system dropdown list and cannot be deleted.");

            await repository.DeleteAsync(data);
        }
    }
}
