using CleanArch.Application.Clients.Commands.Notifications;
using CleanArch.Domain.Abstractions;
using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Clients.Commands
{
    public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand, Client>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        public CreateClientCommandHandler(IUnitOfWork unitOfWork, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        public async Task<Client> Handle(CreateClientCommand request, CancellationToken cancellationToken)
        {
            var newClient = new Client(request.Name, request.Email, request.Phone);
            await _unitOfWork.ClientRepository.AddClient(newClient);
            await _unitOfWork.CommitAsync();
            await _mediator.Publish(new ClientCreatedNotification(newClient), cancellationToken);
            return newClient;

        }
    }
}
