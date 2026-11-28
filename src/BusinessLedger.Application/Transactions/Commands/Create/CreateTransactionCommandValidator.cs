using FluentValidation;

namespace BusinessLedger.Application.Transactions.Commands.Create
{
    public class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
    {
        public CreateTransactionCommandValidator()
        {
            RuleFor(x => x.TransactionTypeId)
                .NotEmpty();

            RuleFor(x => x.TransactionCategoryId)
                .NotEmpty();

            RuleFor(x => x.TransactionStatusId)
                .NotEmpty();

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .PrecisionScale(18, 2, true);

            RuleFor(x => x.TransactionDate)
                .NotEmpty();

            RuleFor(x => x.Remarks)
                .MaximumLength(500);
        }
    }
}
