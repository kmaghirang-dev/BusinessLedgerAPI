using MediatR;
using BusinessLedger.Application.Users.Dtos;

namespace BusinessLedger.Application.Users.Queries.GetAllUsers
{
    public class GetAllUsersQuery : IRequest<IEnumerable<UserSummaryDto>>
    {
    }
}
