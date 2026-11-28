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

namespace BusinessLedger.Application.DropDownDetails.Commands.Create
{
    public class CreateDropDownDetailsCommandHandler(
        ILogger<CreateDropDownDetailsCommandHandler> logger, 
        IMapper mapper, IDropDownCategoryRepository categoryRepository, IDropDownDetailsRepository detailsRepository) : IRequestHandler<CreateDropDownDetailsCommand, Guid>
    {
        public async Task<Guid> Handle(CreateDropDownDetailsCommand request, CancellationToken cancellationToken)
        {
            var dropDownCategoryId = request.DropDownCategoryId;
            var data = await categoryRepository.GetByIdAsync(dropDownCategoryId);

            if (data == null) throw new NotFoundException(nameof(dropDownCategoryId), dropDownCategoryId.ToString());

            await DropDownDetailParentRule.EnsureValidAsync(data, request.ParentDropDownDetailId, detailsRepository);

            var dropDownDetails = mapper.Map<Domain.Entities.DropDownDetail>(request);

            await detailsRepository.CreateAsync(dropDownDetails);

            return dropDownDetails.DropDownCategoryId;
        }
    }
}
