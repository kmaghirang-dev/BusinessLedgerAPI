using FluentValidation;
using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Entities;

namespace BusinessLedger.Application.BusinessRecords.Queries.GetAllPaginated
{
    public class GetAllPaginatedBusinessRecordsQueryValidator : AbstractValidator<GetAllPaginatedBusinessRecordsQuery>
    {
        private readonly int[] allowedPageSizes = [5, 10, 15, 30, 1000];
        private readonly string[] sortBy = [nameof(BusinessRecord.Name), nameof(BusinessRecord.DateCreated)];
        private readonly SortDirection[] allowedSortDirections = [SortDirection.Ascending, SortDirection.Descending];

        public GetAllPaginatedBusinessRecordsQueryValidator()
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
        }
    }
}
