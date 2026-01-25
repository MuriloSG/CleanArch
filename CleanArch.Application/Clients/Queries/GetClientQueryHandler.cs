using CleanArch.Domain.Abstractions.Clients;
using CleanArch.Domain.Entities;
using MediatR;


namespace CleanArch.Application.Clients.Queries
{
    public class GetClientQueryHandler : IRequestHandler<GetClientQuery, IEnumerable<Client>>
    {
        private readonly IClientrepositoryDapper _clientrepositoryDapper;
        public GetClientQueryHandler(IClientrepositoryDapper clientrepositoryDapper)
        {
            _clientrepositoryDapper = clientrepositoryDapper;
        }
        public async Task<IEnumerable<Client>> Handle(GetClientQuery request, CancellationToken cancellationToken)
        {
            
            var clients = await _clientrepositoryDapper.GetAllClients();
            return clients;
        }
    }
}
