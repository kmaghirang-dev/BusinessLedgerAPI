using MediatR;
using BusinessLedger.Application.Transactions.Dtos;

namespace BusinessLedger.Application.Transactions.Queries.GetById
{
    public class GetByIdTransactionQuery(Guid id) : IRequest<GetByIdTransactionDto>
    {
        public Guid Id { get; } = id;
    }
}
