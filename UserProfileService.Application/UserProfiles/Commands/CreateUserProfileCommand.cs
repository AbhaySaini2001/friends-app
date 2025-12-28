using MediatR;

namespace UserProfileService.Application.UserProfiles.Commands
{
    public class CreateUserProfileCommand : IRequest<Guid>
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string Bio { get; set; }
        public Dictionary<string, object>? CustomFields { get; set; }
    }
}
