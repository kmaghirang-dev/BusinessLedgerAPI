using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.DropDownDetails.Commands.Update
{
    public class UpdateDropDownDetailsCommandHandler(
        ILogger<UpdateDropDownDetailsCommandHandler> logger,
        IMapper mapper,
        IDropDownCategoryRepository categoryRepository,
        IDropDownDetailsRepository detailsRepository) : IRequestHandler<UpdateDropDownDetailsCommand>
    {
        public async Task Handle(UpdateDropDownDetailsCommand request, CancellationToken cancellationToken)
        {
            var detailId = request.DropDownDetailId;
            var categoryId = request.DropDownCategoryId;

            var data = await categoryRepository.GetByIdAsync(categoryId);

            if (data == null) throw new NotFoundException(nameof(DropDownCategory), categoryId.ToString());

            var details = data.DropDownDetails?.FirstOrDefault(x => x.DropDownDetailId == detailId);

            if (details == null) throw new NotFoundException(nameof(DropDownDetails), detailId.ToString());

            if (DropDownCategoryValues.LockedDetailCategories.Contains(data.Value) && request.Code != details.Code)
                throw new BadRequestException($"Values of {data.Value} are used by report calculations; their code cannot be changed.");

            await DropDownDetailParentRule.EnsureValidAsync(data, request.ParentDropDownDetailId, detailsRepository);

            mapper.Map(request, details);

            await detailsRepository.SaveChanges();
        }
    }
}
