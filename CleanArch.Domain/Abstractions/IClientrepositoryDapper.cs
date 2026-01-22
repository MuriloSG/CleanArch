using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Abstractions
{
    public interface IClientrepositoryDapper
    {
        Task<IEnumerable<Client>> GetAllClients();
        Task<Client> GetClientById(Guid id);
    }
}
