
using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Abstractions.Users
{
    public interface IUserRepositoryDapper
    {
        Task<IEnumerable<User>> GetActiveUsers();
        Task<User> FindByEmail(string email);
        Task<User> FindById(Guid id);
    }
}
