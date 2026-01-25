
using CleanArch.Domain.Abstractions.Users;
using CleanArch.Domain.Entities;
using CleanArch.Infrastructure.Context;

namespace CleanArch.Infrastructure.Repositories.UsersRepositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> RegisterUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be nul");
            }
            await _context.Users.AddAsync(user);
            return user;

        }
    }
}
