using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.DropDownDetails.Commands.DeleteById;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLedger.Application.DropDownDetails.Commands.Toggle
{
    public class ToggleDropDownDetailsCommandHandler(
        ILogger<DeleteByIdDropDownDetailsCommandHandler> logger,
        IMapper mapper,
        IDropDownCategoryRepository categoryRepository,
        IDropDownDetailsRepository detailsRepository) : IRequestHandler<ToggleDropDownDetailsCommand>
    {
        public async Task Handle(ToggleDropDownDetailsCommand request, CancellationToken cancellationToken)
        {
            var detailId = request.DropDownDetailId;
            var categoryId = request.DropDownCategoryId;

            var data = await categoryRepository.GetByIdAsync(categoryId);

            if (data == null) throw new NotFoundException(nameof(DropDownCategory), categoryId.ToString());

            var details = data.DropDownDetails?.FirstOrDefault(x => x.DropDownDetailId == detailId);

            if (details == null) throw new NotFoundException(nameof(DropDownDetails), detailId.ToString());

            if (!request.IsActive && DropDownCategoryValues.LockedDetailCategories.Contains(data.Value))
                throw new BadRequestException($"Values of {data.Value} are used by report calculations and cannot be disabled.");

            mapper.Map(request, details);

            await detailsRepository.SaveChanges();
        }
    }
}
