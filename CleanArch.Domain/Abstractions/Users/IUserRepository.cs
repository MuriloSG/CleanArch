
using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Abstractions.Users
{
    public interface IUserRepository
    {
        Task<User> RegisterUser(User user);
    }
}
