using MediatR;
using MongoDB.Driver;
using PostService.Application.ManagePosts.Queries;
using PostService.Application.Post.DTOs;
using PostService.Infrastructure.Database;

namespace PostService.Application.Post.Queries.Handlers
{
    public class GetAllPostsHandler(PostDbContext context) : IRequestHandler<GetAllPostsQuery, List<PostDto>>
    {
        private readonly PostDbContext _context = context;

        public async Task<List<PostDto>> Handle(GetAllPostsQuery request, CancellationToken cancellationToken)
        {
            var posts = await _context.UserPosts.Find(_ => true).SortByDescending(p => p.CreatedAt).ToListAsync(cancellationToken: cancellationToken);

            return [.. posts.Select(post => new PostDto
            {
                Id = post.Id,
                Caption = post.Caption,
                Hashtags = post.Hashtags,
                MediaUrls = post.MediaUrls,
                CreatedAt = post.CreatedAt
            })];
        }
    }
}
