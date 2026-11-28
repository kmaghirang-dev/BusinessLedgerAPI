using MediatR;

namespace BusinessLedger.Application.BusinessRecords.Commands.Toggle
{
    public class ToggleBusinessRecordCommand : IRequest
    {
        public Guid BusinessRecordId { get; set; }
        public bool IsActive { get; set; }
    }
}
