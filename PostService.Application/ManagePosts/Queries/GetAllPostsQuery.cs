using MediatR;
using PostService.Application.Post.DTOs;

namespace PostService.Application.ManagePosts.Queries
{
    public class GetAllPostsQuery : IRequest<List<PostDto>> { }
}
