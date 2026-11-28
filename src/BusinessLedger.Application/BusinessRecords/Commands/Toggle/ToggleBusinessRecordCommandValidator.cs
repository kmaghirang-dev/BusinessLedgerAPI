using FluentValidation;

namespace BusinessLedger.Application.BusinessRecords.Commands.Toggle
{
    public class ToggleBusinessRecordCommandValidator : AbstractValidator<ToggleBusinessRecordCommand>
    {
        public ToggleBusinessRecordCommandValidator()
        {
            RuleFor(x => x.IsActive)
                .NotNull();
        }
    }
}
