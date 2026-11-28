using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Users.Dtos;
using BusinessLedger.Domain.Entities;

namespace BusinessLedger.Application.Users.Queries.GetAllUsers
{
    internal class GetAllUsersQueryHandler(ILogger<GetAllUsersQueryHandler> logger, UserManager<User> userManager) : IRequestHandler<GetAllUsersQuery, IEnumerable<UserSummaryDto>>
    {
        public async Task<IEnumerable<UserSummaryDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await userManager.Users
                .OrderBy(x => x.Email)
                .Select(x => new UserSummaryDto { Id = x.Id, Email = x.Email ?? x.UserName ?? x.Id })
                .ToListAsync(cancellationToken);

            return users;
        }
    }
}
