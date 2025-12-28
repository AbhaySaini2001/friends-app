using MediatR;
using Microsoft.AspNetCore.Hosting;
using UserProfileService.Application.UserProfiles.Commands;
using UserProfileService.Infrastructure.Database;

namespace UserProfileService.Application.UserProfiles.Handlers
{
    public class UploadProfileImageCommandHandler : IRequestHandler<UploadProfileImageCommand, bool>
    {
        private readonly UserProfileDbContext _context;

        public UploadProfileImageCommandHandler(UserProfileDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UploadProfileImageCommand request, CancellationToken cancellationToken)
        {
            var profile = await _context.UserProfiles.FindAsync(new object[] { request.ProfileId }, cancellationToken);

            if (profile == null) return false;

            // Save image to wwwroot/uploads
            //var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
            //Directory.CreateDirectory(uploadsFolder);

            //var uniqueFileName = $"{Guid.NewGuid()}_{request.File.FileName}";
            //var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            //using (var stream = new FileStream(filePath, FileMode.Create))
            //{
            //    await request.File.CopyToAsync(stream, cancellationToken);
            //}

            // Update profile image URL in database
            profile.ProfileImageUrl = $"/uploads/{request.FilePath}";
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
