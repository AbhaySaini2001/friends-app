using MediatR;
using Microsoft.AspNetCore.Http;

namespace UserProfileService.Application.UserProfiles.Commands
{
    public class UploadProfileImageCommand(Guid profileId, IFormFile file, string filePath) : IRequest<bool>
    {
        public Guid ProfileId { get; set; } = profileId;
        public IFormFile File { get; set; } = file;
        public string FilePath { get; set; } = filePath;
    }
}
