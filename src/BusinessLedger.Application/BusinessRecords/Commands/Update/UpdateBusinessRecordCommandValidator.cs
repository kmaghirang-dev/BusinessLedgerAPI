using FluentValidation;

namespace BusinessLedger.Application.BusinessRecords.Commands.Update
{
    public class UpdateBusinessRecordCommandValidator : AbstractValidator<UpdateBusinessRecordCommand>
    {
        public UpdateBusinessRecordCommandValidator()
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
