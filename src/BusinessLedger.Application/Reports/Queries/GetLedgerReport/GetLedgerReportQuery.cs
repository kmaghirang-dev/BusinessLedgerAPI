using MediatR;
using BusinessLedger.Application.Reports.Dtos;

namespace BusinessLedger.Application.Reports.Queries.GetLedgerReport
{
    // One report for every page: the main dashboard (no record), a record dashboard (BusinessRecordId) and the Reports page.
    public class GetLedgerReportQuery : IRequest<LedgerReportDto>
    {
        // null = all years (Month is then ignored).
        public int? Year { get; set; }
        public int? Month { get; set; }
        public Guid? BusinessRecordId { get; set; }
        // true = only general transactions (Main Data).
        public bool GeneralOnly { get; set; }
        public Guid? BusinessCategoryId { get; set; }
        public Guid? TransactionTypeId { get; set; }
        public Guid? TransactionCategoryId { get; set; }
        public Guid? TransactionStatusId { get; set; }
        // SuperAdmin only: limit to one owner; ignored for everyone else.
        public string? OwnerId { get; set; }
    }
}
