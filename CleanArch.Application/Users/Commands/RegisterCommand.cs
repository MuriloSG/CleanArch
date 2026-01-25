
using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Users.Commands
{
    public class RegisterCommand : IRequest<User>
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
