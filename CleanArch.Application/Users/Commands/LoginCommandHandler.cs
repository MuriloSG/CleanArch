
using CleanArch.Domain.Abstractions.Auth;
using CleanArch.Domain.Abstractions.Users;
using MediatR;

namespace CleanArch.Application.Users.Commands
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private IUserRepositoryDapper _userRepositoryDapper;
        private IPasswordHash _passwordHash;
        private IJwtTokenGenerator _jwtTokenGenerator;

        public LoginCommandHandler(IUserRepositoryDapper userRepositoryDapper, IPasswordHash passwordHash, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepositoryDapper = userRepositoryDapper;
            _passwordHash = passwordHash;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var userExists = await _userRepositoryDapper.FindByEmail(request.Email);
            if (userExists == null)
            {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            var passwordValid = _passwordHash.Verify(request.Password, userExists.Password);
            if (!passwordValid)
            {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            var token = _jwtTokenGenerator.TokenGenerate(userExists);
            return token;
        }
    }
}
