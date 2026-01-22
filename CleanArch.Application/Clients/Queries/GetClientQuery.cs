using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Clients.Queries
{
    public class GetClientQuery : IRequest<IEnumerable<Client>>
    {
    }
}
