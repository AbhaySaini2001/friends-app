using MediatR;
using Microsoft.AspNetCore.Http;

namespace PostService.Application.Post.Commands
{
    public class CreatePostCommand : IRequest<string>
    {
        public string UserId { get; set; }
        public string Caption { get; set; }
        public List<IFormFile> MediaFiles { get; set; }
    }

}
