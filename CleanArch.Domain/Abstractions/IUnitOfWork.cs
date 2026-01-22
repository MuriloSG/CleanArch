using System.Threading.Tasks;

namespace CleanArch.Domain.Abstractions
{
    public interface IUnitOfWork
    {
        IClientRepository ClientRepository { get; }
        Task CommitAsync();
    }
}
