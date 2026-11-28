using MediatR;

namespace BusinessLedger.Application.BusinessRecords.Commands.Delete
{
    public class DeleteBusinessRecordCommand(Guid id) : IRequest
    {
        public Guid Id { get; } = id;
    }
}
