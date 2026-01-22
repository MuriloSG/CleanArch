using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Clients.Commands
{
    public sealed class CreateClientCommand : IRequest<Client>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
