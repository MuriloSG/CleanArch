using CleanArch.Application.Clients.Queries;
using CleanArch.Application.Users.Commands;
using CleanArch.Application.Users.Queries;
using CleanArch.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.Api.Controllers.Users
{
    [Route("api/v1/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterCommand command)
        {
            var registeredUser = await _mediator.Send(command);
            return CreatedAtAction(nameof(Register), new { id = registeredUser.Id }, registeredUser);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginCommand command)
        {
            var token = await _mediator.Send(command);
            return Ok(new { Token = token });
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> me() 
        {
            var profileId = Guid.Parse(User.FindFirst("userId")?.Value!);
            var query = new GetProfileQuery(profileId);
            var profile = await _mediator.Send(query);
            return Ok(profile);
        }

        [Authorize]
        [HttpGet()]
        public async Task<IActionResult> GetAllActiveUsers()
        {
            var query = new GetAllActiveUsersQuery();
            var activeUsers = await _mediator.Send(query);
            return Ok(activeUsers);
        }
    }
}
