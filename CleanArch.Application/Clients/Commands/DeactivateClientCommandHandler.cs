using CleanArch.Domain.Abstractions;
using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Clients.Commands
{
    public class DeactivateClientCommandHandler : IRequestHandler<DeactivateClientCommand, Client>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeactivateClientCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Client> Handle(DeactivateClientCommand request, CancellationToken cancellationToken)
        {
            var deactivatedClient = await _unitOfWork.ClientRepository.GetById(request.ClientId);
            if (deactivatedClient == null)
            {
                throw new InvalidOperationException("Client not found.");
            }
            deactivatedClient.Deactivate();
            await _unitOfWork.ClientRepository.UpdateClient(deactivatedClient);
            await _unitOfWork.CommitAsync();
            return deactivatedClient;
        }
    }
}
