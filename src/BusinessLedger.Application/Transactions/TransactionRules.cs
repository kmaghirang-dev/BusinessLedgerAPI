using BusinessLedger.Application.Common;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Transactions
{
    // Shared by Create and Update so both enforce the same master-data and ownership rules.
    internal static class TransactionRules
    {
        public static async Task EnsureValidDropDownsAsync(IDropDownCategoryRepository categoryRepository, Guid transactionTypeId, Guid transactionCategoryId, Guid transactionStatusId)
        {
            var type = await LedgerDropDowns.GetActiveDetailAsync(categoryRepository, DropDownCategoryValues.TransactionType, transactionTypeId, "transaction type");
            var category = await LedgerDropDowns.GetActiveDetailAsync(categoryRepository, DropDownCategoryValues.TransactionCategory, transactionCategoryId, "transaction category");

            if (category.ParentDropDownDetailId != type.DropDownDetailId)
                throw new BadRequestException($"{category.DisplayValue} is not a {type.DisplayValue} category.");

            await LedgerDropDowns.GetActiveDetailAsync(categoryRepository, DropDownCategoryValues.TransactionStatus, transactionStatusId, "status");
        }

        // A transaction under a business record always belongs to the record's owner.
        public static async Task<Domain.Entities.BusinessRecord> GetAccessibleRecordAsync(IBusinessRecordsRepository recordsRepository, ILedgerAuthorizationService ledgerAuthorizationService, Guid businessRecordId)
        {
            var record = await recordsRepository.GetByIdAsync(businessRecordId);

            if (record == null || !ledgerAuthorizationService.CanAccess(record.OwnerId))
                throw new NotFoundException("BusinessRecord", businessRecordId.ToString());

            if (!record.IsActive) throw new BadRequestException($"{record.Name} is inactive; reactivate it before adding transactions.");

            return record;
        }
    }
}
