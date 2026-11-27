using MediatR;
using BusinessLedger.Application.Projects.Dtos;

namespace BusinessLedger.Application.Projects.Queries.GetAll
{
    public class GetAllProjectsQuery : IRequest<IEnumerable<GetAllProjectsDto>>
    {
    }
}
