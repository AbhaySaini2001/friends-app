using MediatR;
using UserProfileService.Application.DTOs;

namespace UserProfileService.Application.UserProfiles.Queries
{
    public class GetUserProfileByIdQuery(Guid id) : IRequest<UserProfileDto>
    {
        public Guid Id { get; set; } = id;
    }
}
