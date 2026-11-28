using MediatR;
using BusinessLedger.Application.Users.Dtos;

namespace BusinessLedger.Application.Users.Queries.GetCurrentUserInfo
{
    public class GetCurrentUserInfoQuery : IRequest<CurrentUserInfoDto>
    {
    }
}
