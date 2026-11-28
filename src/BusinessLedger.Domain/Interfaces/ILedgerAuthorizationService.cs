namespace BusinessLedger.Domain.Interfaces
{
    public interface ILedgerAuthorizationService
    {
        // The owner a ledger query is limited to: always the caller, except a SuperAdmin, who may name one owner or pass null for everyone.
        string? GetOwnerScope(string? requestedOwnerId);
        bool CanAccess(string ownerId);
    }
}
