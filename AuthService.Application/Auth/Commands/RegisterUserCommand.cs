using MediatR;

namespace AuthService.Application.Auth.Commands
{
    public record RegisterUserCommand(string Username, string Email, string Password) : IRequest<AuthResponse>;
}
