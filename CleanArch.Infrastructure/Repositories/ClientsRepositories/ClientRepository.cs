using CleanArch.Domain.Abstractions.Clients;
using CleanArch.Domain.Entities;
using CleanArch.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infrastructure.Repositories.ClientsRepositories
{
    public class ClientRepository : IClientRepository
    {
        protected readonly AppDbContext _context;

        public ClientRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Client> AddClient(Client client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client), "Client cannot be null");
            }
            await _context.Clients.AddAsync(client);
            return client;
        }

        public async Task<bool> DeleteClient(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Invalid client ID", nameof(id));
            }
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return false;
            }
            _context.Clients.Remove(client);
            return true;
        }

        public async Task<IEnumerable<Client>> GetAll()
        {
            var clients = await _context.Clients.Where(c => c.IsActive).ToListAsync();
            return clients;
        }

        public async Task<Client> GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Invalid client ID", nameof(id));
            }

            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                throw new KeyNotFoundException("Client not found");
            }

            return client;
        }

        public Task<Client> UpdateClient(Client client)
        {
            _context.Clients.Update(client);
            return Task.FromResult(client);
        }
    }
}
