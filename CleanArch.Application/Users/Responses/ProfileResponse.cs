
namespace CleanArch.Application.Users.Responses
{
    public class ProfileResponse
    {
        public string UserName { get; set; } = default!;
        public DateTime LastLogin { get; set; }
        public string Email { get; set; } = default!;
    }
}
