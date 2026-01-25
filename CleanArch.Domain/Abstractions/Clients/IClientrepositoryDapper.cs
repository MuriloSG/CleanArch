using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Abstractions.Clients
{
    public interface IClientrepositoryDapper
    {
        Task<IEnumerable<Client>> GetAllClients();
        Task<Client> GetClientById(Guid id);
    }
}
