using MediatR;
using PostService.Application.Post.DTOs;

namespace PostService.Application.Post.Queries
{
    public class GetPostByIdQuery : IRequest<PostDto>
    {
        public string Id { get; set; }
    }
}
