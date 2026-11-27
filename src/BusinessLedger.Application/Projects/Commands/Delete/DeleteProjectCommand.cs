using MediatR;

namespace BusinessLedger.Application.Projects.Commands.Delete
{
    public class DeleteProjectCommand(Guid id) : IRequest
    {
        public Guid Id { get; } = id;
    }
}
