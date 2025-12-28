using MediatR;
using PostService.Domain.Entities;
using System.Text.RegularExpressions;
using PostService.Infrastructure.Database;
using PostService.Application.Post.Commands;

namespace PostService.Application.ManagePosts.Commands.Handlers
{
    public class CreatePostHandler(PostDbContext context) : IRequestHandler<CreatePostCommand, string>
    {
        private readonly PostDbContext _context = context;
        //private readonly IWebHostEnvironment _env = env;

        public async Task<string> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        {
            var mediaUrls = new List<string>();
            var uploadDir = Path.Combine(@"D:\\Data", "uploads");
            Directory.CreateDirectory(uploadDir);

            foreach (var file in request.MediaFiles)
            {
                var filename = $"{Guid.NewGuid()}_{file.FileName}";
                var path = Path.Combine(uploadDir, filename);
                using var stream = new FileStream(path, FileMode.Create);
                await file.CopyToAsync(stream, cancellationToken);
                mediaUrls.Add($"/uploads/{filename}");
            }

            var hashtags = Regex.Matches(request.Caption, @"#\w+")
                                .Select(m => m.Value)
                                .ToList();

            var post = new UserPost
            {
                Id = Guid.NewGuid().ToString(),
                UserId = request.UserId,
                Caption = request.Caption,
                MediaUrls = mediaUrls,
                Hashtags = hashtags
            };

            await _context.UserPosts.InsertOneAsync(post);
            return post.Id;
        }
    }

}
