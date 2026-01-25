
using CleanArch.Application.Users.Responses;
using MediatR;

namespace CleanArch.Application.Users.Queries
{
    public class GetAllActiveUsersQuery : IRequest<IEnumerable<ProfileResponse>>
    {
    }
}
