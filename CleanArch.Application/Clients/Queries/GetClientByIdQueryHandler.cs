using CleanArch.Domain.Abstractions.Clients;
using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Clients.Queries
{
    public class GetClientByIdQueryHandler : IRequestHandler<GetClientByIdQuery, Client>
    {
        private readonly IClientrepositoryDapper _clientrepositoryDapper;
        public GetClientByIdQueryHandler(IClientrepositoryDapper clientrepositoryDapper)
        {
            _clientrepositoryDapper = clientrepositoryDapper;
        }

        public async Task<Client> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
        {
            var client = await _clientrepositoryDapper.GetClientById(request.ClientId);
            if (client == null)
            {
                throw new InvalidOperationException("Client not found");
            }
            return client;
        }
    }
}
