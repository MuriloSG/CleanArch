using CleanArch.Application.Users.Responses;
using MediatR;

namespace CleanArch.Application.Users.Queries
{
    public class GetProfileQuery : IRequest<ProfileResponse>
    {
        public GetProfileQuery(Guid id)
        {
            this.id = id;
        }

        public Guid id { get; set; }
    }
}
