using CleanArch.Domain.Abstractions.Auth;
using Microsoft.AspNetCore.Identity;

namespace CleanArch.Infrastructure.Repositories.Auth
{
    public class PasswordHash : IPasswordHash
    {
        private readonly PasswordHasher<object> _hasher;

        public PasswordHash()
        {
            _hasher = new PasswordHasher<object>();
        }

        public string Hash(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public bool Verify(string password, string passwordHash)
        {
            var result = _hasher.VerifyHashedPassword(
                null!,
                passwordHash,
                password
            );

            return result == PasswordVerificationResult.Success;
        }
    }
}
