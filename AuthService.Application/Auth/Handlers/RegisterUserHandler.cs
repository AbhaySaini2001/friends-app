using MediatR;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using AuthService.Application.Auth.Commands;
using AuthService.Application.Common.Interfaces;

namespace AuthService.Application.Auth.Handlers
{
    public class RegisterUserHandler(
        UserManager<User> userManager,
        ITokenService tokenService) : IRequestHandler<RegisterUserCommand, AuthResponse>
    {
        private readonly UserManager<User> _userManager = userManager;
        private readonly ITokenService _tokenService = tokenService;

        public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = new User
                {
                    UserName = request.Username,
                    Email = request.Email
                };

                var result = await _userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
                }

                var token = _tokenService.GenerateToken(user);
                var refresh = _tokenService.GenerateRefreshToken();

                return new AuthResponse
                {
                    Token = token,
                    RefreshToken = refresh,
                    Username = user.UserName ?? string.Empty
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
