using MediatR;
using BusinessLedger.Application.BusinessRecords.Dtos;

namespace BusinessLedger.Application.BusinessRecords.Queries.GetById
{
    public class GetByIdBusinessRecordQuery(Guid id) : IRequest<GetByIdBusinessRecordDto>
    {
        public Guid Id { get; } = id;
    }
}
