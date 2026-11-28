using MediatR;
using BusinessLedger.Application.Common;
using BusinessLedger.Application.Transactions.Dtos;

namespace BusinessLedger.Application.Transactions.Queries.GetAllPaginated
{
    public class GetAllPaginatedTransactionsQuery : IRequest<PagedResult<GetAllTransactionsDto>>
    {
        public string? SearchPhrase { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SortBy { get; set; }
        public SortDirection SortDirection { get; set; }
        public Guid? BusinessRecordId { get; set; }
        // true = only general transactions (Main Data).
        public bool GeneralOnly { get; set; }
        public Guid? BusinessCategoryId { get; set; }
        public Guid? TransactionTypeId { get; set; }
        public Guid? TransactionCategoryId { get; set; }
        public Guid? TransactionStatusId { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        // SuperAdmin only: limit to one owner; ignored for everyone else.
        public string? OwnerId { get; set; }
    }
}
