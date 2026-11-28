using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLedger.Application.DropDownCategory.Commands.Toggle
{
    public class ToggleDropDownCategoryCommandHandler(ILogger<ToggleDropDownCategoryCommandHandler> logger, IMapper mapper, IDropDownCategoryRepository repository) : IRequestHandler<ToggleDropDownCategoryCommand>
    {
        public async Task Handle(ToggleDropDownCategoryCommand request, CancellationToken cancellationToken)
        {
            var id = request.DropDownCategoryId;
            var data = await repository.GetByIdAsync(id) ?? 
                       throw new NotFoundException(nameof(DropDownCategory), id.ToString());

            if (!request.IsActive && DropDownCategoryValues.SystemCategories.Contains(data.Value))
                throw new BadRequestException($"{data.Value} is a system dropdown list and cannot be disabled.");

            mapper.Map(request, data);

            await repository.SaveChanges();
        }
    }
}
