
using CleanArch.Application.Users.Responses;
using CleanArch.Domain.Abstractions.Users;
using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Users.Queries
{
    public class GetAllActiveUsersQueryHandler : IRequestHandler<GetAllActiveUsersQuery, IEnumerable<ProfileResponse>>
    {
        private readonly IUserRepositoryDapper _userRepositoryDapper;

        public GetAllActiveUsersQueryHandler(IUserRepositoryDapper userRepositoryDapper)
        {
            _userRepositoryDapper = userRepositoryDapper;
        }

        public async Task<IEnumerable<ProfileResponse>> Handle(GetAllActiveUsersQuery request, CancellationToken cancellationToken)
        {
            var activeUsers = await _userRepositoryDapper.GetActiveUsers();
            var response = activeUsers.Select(u => new ProfileResponse
            {
                UserName = u.UserName,
                Email = u.Email,
                LastLogin = u.LastLogin
            });
            return response;
        }
    }
}
