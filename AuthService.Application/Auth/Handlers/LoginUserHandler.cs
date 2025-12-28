using AuthService.Application.Auth.Commands;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Application.Auth.Handlers
{
    public class LoginUserHandler(UserManager<User> userManager, 
        SignInManager<User> signInManager, 
        ITokenService tokenService
        ) : IRequestHandler<LoginUserCommand, AuthResponse>
    {
        private readonly UserManager<User> _userManager = userManager;
        private readonly SignInManager<User> _signInManager = signInManager;
        private readonly ITokenService _tokenService = tokenService;

        public async Task<AuthResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(request.Email)
                      ?? throw new UnauthorizedAccessException("Invalid credentials");

                var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
                if (!result.Succeeded)
                {
                    throw new UnauthorizedAccessException("Invalid credentials");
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
