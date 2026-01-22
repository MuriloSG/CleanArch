using CleanArch.Domain.Abstractions;
using CleanArch.Infrastructure.Context;


namespace CleanArch.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private IClientRepository? _clientRepository;
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IClientRepository ClientRepository
        {
            get
            {
                if (_clientRepository == null)
                {
                    _clientRepository = new ClientRepository(_context);
                }
                return _clientRepository;
            }
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
