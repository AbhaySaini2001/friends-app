using MediatR;
using UserProfileService.Application.UserProfiles.Commands;
using UserProfileService.Domain.Entities;
using UserProfileService.Infrastructure.Database;

namespace UserProfileService.Application.UserProfiles.Handlers
{
    public class CreateUserProfileHandler : IRequestHandler<CreateUserProfileCommand, Guid>
    {
        private readonly UserProfileDbContext _context;

        public CreateUserProfileHandler(UserProfileDbContext context) => _context = context;

        public async Task<Guid> Handle(CreateUserProfileCommand request, CancellationToken cancellationToken)
        {
            var entity = new UserProfile
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                DisplayName = request.FullName,
                Bio = request.Bio,
                ExtraFields = request.CustomFields ?? []
            };

            _context.UserProfiles.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }

}
