using MediatR;

namespace BusinessLedger.Application.Transactions.Commands.Delete
{
    public class DeleteTransactionCommand(Guid id) : IRequest
    {
        public Guid Id { get; } = id;
    }
}
