using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.DropDownCategory.Commands.Create;
using BusinessLedger.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Constants;

namespace BusinessLedger.Application.DropDownCategory.Commands.Update
{
    public class UpdateDropDownCategoryCommandHandler(ILogger<CreateDropDownCategoryCommandHandler> logger, IMapper mapper, IDropDownCategoryRepository repository) : IRequestHandler<UpdateDropDownCategoryCommand>
    {
        public async Task Handle(UpdateDropDownCategoryCommand request, CancellationToken cancellationToken)
        {
            var id = request.DropDownCategoryId;
            var data = await repository.GetByIdAsync(id) ??
                       throw new NotFoundException(nameof(DropDownCategory), id.ToString());

            if (DropDownCategoryValues.SystemCategories.Contains(data.Value) &&
                (request.Value != data.Value || request.ParentDropDownCategoryId != data.ParentDropDownCategoryId))
                throw new BadRequestException($"{data.Value} is a system dropdown list; its name and parent list cannot be changed.");

            if (request.ParentDropDownCategoryId is Guid parentId &&
                (parentId == id || await repository.GetByIdAsync(parentId) == null))
                throw new BadRequestException("The parent dropdown category is not valid.");

            mapper.Map(request, data);

            await repository.SaveChanges();
        }
    }
}
