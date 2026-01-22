

using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Clients.Commands.Notifications
{
    public class ClientCreatedNotification : INotification
    {
        public Client Client { get; }
        public ClientCreatedNotification(Client client)
        {
            Client = client;
        }
    }
}
