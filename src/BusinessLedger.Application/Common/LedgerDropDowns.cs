using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Common
{
    // Ledger records reference dropdown values; a referenced value must be an active value of the expected list.
    internal static class LedgerDropDowns
    {
        public static async Task<Domain.Entities.DropDownDetail> GetActiveDetailAsync(IDropDownCategoryRepository repository, string categoryValue, Guid detailId, string label)
        {
            var category = await repository.GetByValueAsync(categoryValue);
            var detail = category?.DropDownDetails?.FirstOrDefault(x => x.DropDownDetailId == detailId && x.IsActive);
            return detail ?? throw new BadRequestException($"Select a valid {label}.");
        }
    }
}
