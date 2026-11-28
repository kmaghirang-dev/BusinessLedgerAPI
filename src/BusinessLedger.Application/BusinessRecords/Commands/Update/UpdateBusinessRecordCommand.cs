using MediatR;

namespace BusinessLedger.Application.BusinessRecords.Commands.Update
{
    public class UpdateBusinessRecordCommand : IRequest
    {
        public Guid BusinessRecordId { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid BusinessCategoryId { get; set; }
        public string? Details { get; set; }
    }
}
