using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Projects.Dtos;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Projects.Queries.GetById
{
    public class GetByIdProjectQueryHandler(ILogger<GetByIdProjectQueryHandler> logger, IMapper mapper, IProjectsRepository repository) : IRequestHandler<GetByIdProjectQuery, GetByIdProjectDto>
    {
        public async Task<GetByIdProjectDto> Handle(GetByIdProjectQuery request, CancellationToken cancellationToken)
        {
            var id = request.Id;
            var data = await repository.GetByIdAsync(id) ??
                       throw new NotFoundException(nameof(Projects), id.ToString());

            return mapper.Map<GetByIdProjectDto>(data);
        }
    }
}
