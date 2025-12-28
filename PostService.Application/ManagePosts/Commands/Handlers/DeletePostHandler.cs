using MediatR;
using MongoDB.Driver;
using PostService.Application.Post.Commands;
using PostService.Domain.Entities;
using PostService.Infrastructure.Database;

namespace PostService.Application.ManagePosts.Commands.Handlers
{
    public class DeletePostHandler(PostDbContext context) : IRequestHandler<DeletePostCommand, bool>
    {
        private readonly PostDbContext _context = context;

        public async Task<bool> Handle(DeletePostCommand request, CancellationToken cancellationToken)
        {
            var filter = Builders<UserPost>.Filter.Eq(p => p.Id, request.Id) & Builders<UserPost>.Filter.Eq(p => p.UserId, request.UserId);
            var result = await _context.UserPosts.DeleteOneAsync(filter, cancellationToken);
            return result.DeletedCount > 0;
        }
    }
}
