using MediatR;
using Microsoft.Extensions.Logging;

namespace CleanArch.Application.Clients.Commands.Notifications
{
    public class ClientCreatedWhatsappHandler : INotificationHandler<ClientCreatedNotification>
    {
        private readonly ILogger<ClientCreatedWhatsappHandler> _logger;

        public ClientCreatedWhatsappHandler(ILogger<ClientCreatedWhatsappHandler> logger)
        {
            _logger = logger;
        }

        public async Task Handle(ClientCreatedNotification notification, CancellationToken cancellationToken)
        {
            
            _logger.LogInformation($"WhatsApp message sent to client {notification.Client.Phone}");
            // Logica para envio de mensagens via api  oficial do WhatsApp Business
            await Task.CompletedTask;
        }
    }
}
