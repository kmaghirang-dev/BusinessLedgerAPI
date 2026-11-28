using FluentValidation;
using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Entities;

namespace BusinessLedger.Application.Transactions.Queries.GetAllPaginated
{
    public class GetAllPaginatedTransactionsQueryValidator : AbstractValidator<GetAllPaginatedTransactionsQuery>
    {
        private readonly int[] allowedPageSizes = [5, 10, 15, 30];
        private readonly string[] sortBy = [nameof(Transaction.TransactionDate), nameof(Transaction.Amount)];
        private readonly SortDirection[] allowedSortDirections = [SortDirection.Ascending, SortDirection.Descending];

        public GetAllPaginatedTransactionsQueryValidator()
        {
            RuleFor(r => r.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(r => r.PageSize)
                .Must(value => allowedPageSizes.Contains(value))
                .WithMessage($"Page size must be one of the allowed values. ({string.Join(", ", allowedPageSizes)})");

            RuleFor(r => r.SortBy)
                .Must(value => sortBy.Contains(value))
                .When(q => q.SortBy != null)
                .WithMessage($"Sort by must be one of the allowed values. ({string.Join(", ", sortBy)})");

            RuleFor(r => r.SortDirection)
                .Must(value => allowedSortDirections.Contains(value))
                .When(q => q.SortBy != null)
                .WithMessage($"Sort direction must be one of the allowed values. ({string.Join(", ", allowedSortDirections)})");

            RuleFor(r => r.Year)
                .InclusiveBetween(1900, 9999)
                .When(q => q.Year != null);

            RuleFor(r => r.Month)
                .InclusiveBetween(1, 12)
                .When(q => q.Month != null);
        }
    }
}
