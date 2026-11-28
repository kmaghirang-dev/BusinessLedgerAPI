using MediatR;

namespace BusinessLedger.Application.Transactions.Commands.Update
{
    public class UpdateTransactionCommand : IRequest
    {
        public Guid TransactionId { get; set; }
        // null = general transaction (Main Data).
        public Guid? BusinessRecordId { get; set; }
        public Guid TransactionTypeId { get; set; }
        public Guid TransactionCategoryId { get; set; }
        public Guid TransactionStatusId { get; set; }
        public decimal Amount { get; set; }
        public DateOnly TransactionDate { get; set; }
        public string? Remarks { get; set; }
    }
}
