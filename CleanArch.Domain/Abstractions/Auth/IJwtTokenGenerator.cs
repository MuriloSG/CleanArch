
using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Abstractions.Auth
{
    public interface IJwtTokenGenerator
    {
        string TokenGenerate(User user);
    }
}
