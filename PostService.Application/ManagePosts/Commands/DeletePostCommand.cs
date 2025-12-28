using MediatR;

namespace PostService.Application.Post.Commands
{
    public class DeletePostCommand : IRequest<bool>
    {
        public string Id { get; set; }
        public string UserId { get; set; } // to validate ownership
    }
}
