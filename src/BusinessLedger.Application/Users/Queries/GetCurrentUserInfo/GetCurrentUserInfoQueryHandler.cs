using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Users.Dtos;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Exceptions;

namespace BusinessLedger.Application.Users.Queries.GetCurrentUserInfo
{
    internal class GetCurrentUserInfoQueryHandler(ILogger<GetCurrentUserInfoQueryHandler> logger, IUserContext userContext) : IRequestHandler<GetCurrentUserInfoQuery, CurrentUserInfoDto>
    {
        public Task<CurrentUserInfoDto> Handle(GetCurrentUserInfoQuery request, CancellationToken cancellationToken)
        {
            var currentUser = userContext.GetCurrentUser() ?? throw new ForbidException();

            return Task.FromResult(new CurrentUserInfoDto
            {
                Id = currentUser.Id,
                Email = currentUser.UserName,
                Roles = currentUser.Roles.ToList(),
                IsSuperAdmin = currentUser.IsInRole(UserRoles.SuperAdmin)
            });
        }
    }
}
