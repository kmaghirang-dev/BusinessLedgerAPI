using FluentValidation;

namespace BusinessLedger.Application.MediaLibrary.Commands.Toggle
{
    public class ToggleMediaLibraryCommandValidator : AbstractValidator<ToggleMediaLibraryCommand>
    {
        public ToggleMediaLibraryCommandValidator()
        {
            RuleFor(x => x.IsActive)
                .NotNull();
        }
    }
}
