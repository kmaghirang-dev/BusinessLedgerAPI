using BusinessLedger.Application.Users;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;
using BusinessLedger.Domain.Interfaces;

namespace BusinessLedger.Infrastructure.Authorization.Services
{
    // Ledger data is owned per user; only SuperAdmin sees across owners. Every ledger query and command goes through here.
    public class LedgerAuthorizationService(IUserContext userContext) : ILedgerAuthorizationService
    {
        public string? GetOwnerScope(string? requestedOwnerId)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            if (currentUser.IsInRole(UserRoles.SuperAdmin))
                return string.IsNullOrWhiteSpace(requestedOwnerId) ? null : requestedOwnerId;

            return currentUser.Id;
        }

        public bool CanAccess(string ownerId)
        {
            var currentUser = userContext.GetCurrentUser();
            if (currentUser == null) return false;

            return currentUser.IsInRole(UserRoles.SuperAdmin) || currentUser.Id == ownerId;
        }
    }
}
