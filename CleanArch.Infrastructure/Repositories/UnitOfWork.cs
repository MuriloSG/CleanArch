using CleanArch.Domain.Abstractions;
using CleanArch.Domain.Abstractions.Clients;
using CleanArch.Domain.Abstractions.Users;
using CleanArch.Infrastructure.Context;
using CleanArch.Infrastructure.Repositories.ClientsRepositories;
using CleanArch.Infrastructure.Repositories.UsersRepositories;


namespace CleanArch.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private IClientRepository? _clientRepository;
        private IUserRepository? _userRepository;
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

        public IUserRepository UserRepository
        {
            get 
            { 
                if(_userRepository == null)
                {
                    _userRepository = new UserRepository(_context);
                }
                return _userRepository;
            }
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
