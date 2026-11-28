using FluentValidation;

namespace BusinessLedger.Application.BusinessRecords.Commands.Create
{
    public class CreateBusinessRecordCommandValidator : AbstractValidator<CreateBusinessRecordCommand>
    {
        public CreateBusinessRecordCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.BusinessCategoryId)
                .NotEmpty();

            RuleFor(x => x.Details)
                .MaximumLength(1000);
        }
    }
}
