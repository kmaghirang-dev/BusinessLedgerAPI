using MediatR;

namespace BusinessLedger.Application.BusinessRecords.Commands.Create
{
    public class CreateBusinessRecordCommand : IRequest<Guid>
    {
        public string Name { get; set; } = string.Empty;
        public Guid BusinessCategoryId { get; set; }
        public string? Details { get; set; }
    }
}
