using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Projects.Dtos;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Projects.Queries.GetAll
{
    public class GetAllProjectsQueryHandler(ILogger<GetAllProjectsQueryHandler> logger, IMapper mapper, IProjectsRepository repository) : IRequestHandler<GetAllProjectsQuery, IEnumerable<GetAllProjectsDto>>
    {
        public async Task<IEnumerable<GetAllProjectsDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
        {
            var data = await repository.GetAllAsync();
            data = data.Where(x => x.IsActive);
            return mapper.Map<IEnumerable<GetAllProjectsDto>>(data);
        }
    }
}
