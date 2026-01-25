
using CleanArch.Domain.Abstractions;
using CleanArch.Domain.Abstractions.Auth;
using CleanArch.Domain.Abstractions.Users;
using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Users.Commands
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, User>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepositoryDapper _userRepositoryDapper;
        private readonly IPasswordHash _passwordHasg;

        public RegisterCommandHandler(IUnitOfWork unitOfWork, IUserRepositoryDapper userRepositoryDapper, IPasswordHash passwordHasg)
        {
            _unitOfWork = unitOfWork;
            _userRepositoryDapper = userRepositoryDapper;
            _passwordHasg = passwordHasg;
        }

        public async Task<User> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var userExists = await _userRepositoryDapper.FindByEmail(request.Email);
            if (userExists != null)
            {
                throw new InvalidOperationException("Invalid credentials");
            }

            var hashedPassword = _passwordHasg.Hash(request.Password);
            
            var newUser = new User
            {
                UserName = request.UserName,
                Email = request.Email,
                Password = hashedPassword,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _unitOfWork.UserRepository.RegisterUser(newUser);
            await _unitOfWork.CommitAsync();
            return newUser;
        }
    }
}
