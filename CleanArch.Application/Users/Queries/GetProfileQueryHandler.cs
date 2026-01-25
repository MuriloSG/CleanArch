
using CleanArch.Application.Users.Responses;
using CleanArch.Domain.Abstractions.Users;
using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Users.Queries
{
    public class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, ProfileResponse>
    {
        private readonly IUserRepositoryDapper _userRepositoryDapper;

        public GetProfileQueryHandler(IUserRepositoryDapper userRepositoryDapper)
        {
            _userRepositoryDapper = userRepositoryDapper;
        }

        public async Task<ProfileResponse> Handle(GetProfileQuery request, CancellationToken cancellationToken)
        {
            var profileExists = await _userRepositoryDapper.FindById(request.id);
            if(profileExists == null)
            {
                throw new KeyNotFoundException("User not found");
            }
            var profileResponse = new ProfileResponse
            {
                UserName = profileExists.UserName,
                Email = profileExists.Email,
                LastLogin = profileExists.LastLogin
            };

            return profileResponse;
        }
    }
}
