using MediatR;
using MongoDB.Driver;
using PostService.Application.Post.DTOs;
using PostService.Infrastructure.Database;

namespace PostService.Application.Post.Queries.Handlers
{
    public class GetPostByIdHandler : IRequestHandler<GetPostByIdQuery, PostDto>
    {
        private readonly PostDbContext _context;

        public GetPostByIdHandler(PostDbContext context)
        {
            _context = context;
        }

        public async Task<PostDto> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
        {
            var post = await _context.UserPosts.Find(p => p.Id == request.Id).FirstOrDefaultAsync();
            if (post == null) return null;

            return new PostDto
            {
                Id = post.Id,
                Caption = post.Caption,
                Hashtags = post.Hashtags,
                MediaUrls = post.MediaUrls,
                CreatedAt = post.CreatedAt
            };
        }
    }
}
