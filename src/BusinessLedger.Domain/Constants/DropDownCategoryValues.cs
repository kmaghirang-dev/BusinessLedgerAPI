namespace BusinessLedger.Domain.Constants
{
    public static class DropDownCategoryValues
    {
        public const string MediaType = "MediaType";
        public const string MediaStatus = "MediaStatus";
        public const string BusinessCategory = "BusinessCategory";
        public const string TransactionType = "TransactionType";
        public const string TransactionCategory = "TransactionCategory";
        public const string FinancialEffect = "FinancialEffect";
        public const string TransactionStatus = "TransactionStatus";

        // The ledger looks these categories up by Value, so they cannot be renamed, re-parented, disabled or deleted.
        public static readonly string[] SystemCategories = [BusinessCategory, TransactionType, TransactionCategory, FinancialEffect, TransactionStatus];

        // Report calculations read the codes of these categories' details, so those details cannot be re-coded, disabled or deleted.
        public static readonly string[] LockedDetailCategories = [TransactionType, FinancialEffect];
    }
}
