using CleanArch.Domain.Abstractions;
using CleanArch.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Application.Clients.Commands
{
    public class ActivateClientCommandHandler : IRequestHandler<ActivateClientCommand, Client>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ActivateClientCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Client> Handle(ActivateClientCommand request, CancellationToken cancellationToken)
        {
            var client = await _unitOfWork.ClientRepository.GetById(request.ClientId);
            if( client == null)
            {
                throw new InvalidOperationException("Client not found");
            }
            client.Activate();
            await _unitOfWork.ClientRepository.UpdateClient(client);
            await _unitOfWork.CommitAsync();
            return client;

        }
    }
}
