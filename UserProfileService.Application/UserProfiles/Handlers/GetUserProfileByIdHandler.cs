using MediatR;
using Microsoft.EntityFrameworkCore;
using UserProfileService.Application.DTOs;
using UserProfileService.Application.UserProfiles.Queries;
using UserProfileService.Infrastructure.Database;

namespace UserProfileService.Application.UserProfiles.Handlers
{
    public class GetUserProfileByIdHandler(UserProfileDbContext context) : IRequestHandler<GetUserProfileByIdQuery, UserProfileDto?>
    {
        private readonly UserProfileDbContext _context = context;

        public async Task<UserProfileDto?> Handle(GetUserProfileByIdQuery request, CancellationToken cancellationToken)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

            if (profile == null) return null;

            return new UserProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                FullName = profile.DisplayName,
                Bio = profile.Bio,
                ProfileImageUrl = profile.ProfileImageUrl,
                CustomFields = profile.ExtraFields ?? []
            };
        }
    }
}
