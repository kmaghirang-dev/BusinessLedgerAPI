using MediatR;
using BusinessLedger.Application.BusinessRecords.Dtos;

namespace BusinessLedger.Application.BusinessRecords.Queries.GetAll
{
    public class GetAllBusinessRecordsQuery : IRequest<IEnumerable<GetAllBusinessRecordsDto>>
    {
        // SuperAdmin only: limit to one owner; ignored for everyone else.
        public string? OwnerId { get; set; }
    }
}
