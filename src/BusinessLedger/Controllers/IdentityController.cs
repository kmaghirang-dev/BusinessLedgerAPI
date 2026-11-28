using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BusinessLedger.Application.Users.Commands.AssignUserRole;
using BusinessLedger.Application.Users.Commands.UnassignUserRole;
using BusinessLedger.Application.Users.Commands.UpdateUserDetails;
using BusinessLedger.Application.Users.Queries.GetAllUsers;
using BusinessLedger.Application.Users.Queries.GetCurrentUserInfo;
using BusinessLedger.Domain.Constants;

namespace BusinessLedger.API.Controllers
{
    [ApiController]
    [Route("api/identity")]
    public class IdentityController(IMediator mediator) : ControllerBase
    {
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUserInfo()
        {
            return Ok(await mediator.Send(new GetCurrentUserInfoQuery()));
        }

        [HttpGet("users")]
        [Authorize(Roles = UserRoles.SuperAdmin)]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(await mediator.Send(new GetAllUsersQuery()));
        }

        [HttpPatch("user")]
        [Authorize]
        public async Task<IActionResult> UpdateUserDetails(UpdateUserDetailsCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }

        [HttpPatch("userRole")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> AssignUserRoleCommand(AssignUserRoleCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("userRole")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> UnassignUserRoleCommand(UnassignUserRoleCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }
    }
}
