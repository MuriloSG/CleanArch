using CleanArch.Domain.Abstractions.Clients;
using CleanArch.Domain.Abstractions.Users;
using System.Threading.Tasks;

namespace CleanArch.Domain.Abstractions
{
    public interface IUnitOfWork
    {
        IClientRepository ClientRepository { get; }
        IUserRepository UserRepository { get; }
        Task CommitAsync();
    }
}
