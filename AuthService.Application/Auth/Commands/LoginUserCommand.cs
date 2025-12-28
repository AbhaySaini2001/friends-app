using MediatR;

namespace AuthService.Application.Auth.Commands
{
    public record LoginUserCommand(string Email, string Password) : IRequest<AuthResponse>;
}
