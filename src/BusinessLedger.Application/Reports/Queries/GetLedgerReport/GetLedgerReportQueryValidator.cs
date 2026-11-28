using FluentValidation;

namespace BusinessLedger.Application.Reports.Queries.GetLedgerReport
{
    public class GetLedgerReportQueryValidator : AbstractValidator<GetLedgerReportQuery>
    {
        public GetLedgerReportQueryValidator()
        {
            RuleFor(r => r.Year)
                .InclusiveBetween(1900, 9999)
                .When(q => q.Year != null);

            RuleFor(r => r.Month)
                .InclusiveBetween(1, 12)
                .When(q => q.Month != null);

            RuleFor(r => r.Month)
                .Null()
                .When(q => q.Year == null)
                .WithMessage("Select a year to filter by month.");
        }
    }
}
