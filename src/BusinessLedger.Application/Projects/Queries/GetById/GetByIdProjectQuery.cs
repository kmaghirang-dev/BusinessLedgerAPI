using MediatR;
using BusinessLedger.Application.Projects.Dtos;

namespace BusinessLedger.Application.Projects.Queries.GetById
{
    public class GetByIdProjectQuery(Guid id) : IRequest<GetByIdProjectDto>
    {
        public Guid Id { get; } = id;
    }
}
