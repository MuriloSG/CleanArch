using CleanArch.Domain.Entities;


namespace CleanArch.Domain.Abstractions
{
    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAll();
        Task<Client> GetById(Guid id);
        Task<Client> AddClient(Client client);
        Task<Client> UpdateClient(Client client);
        Task<bool> DeleteClient(Guid id);
    }
}
