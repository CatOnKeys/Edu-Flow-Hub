using Microsoft.AspNetCore.Identity;
using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Exceptions;
using EduFlowHub.Application.Services;

namespace EduFlowHub.Infrastructure.Identity
{
    public class AuthService : IAuthGateway
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly JwtService _jwtService;

        public AuthService(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            JwtService jwtService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
        }

        public async Task<string> CreateUserAsync(string userName, string password)
        {
            var user = new IdentityUser
            {
                UserName = userName
            };

            var createResult = await _userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                var message = string.Join(
                    "; ",
                    createResult.Errors.Select(error => error.Description));

                throw new RegistrationException(message);
            }

            return user.Id;
        }

        public async Task AddToRoleAsync(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException(
                    "Созданный пользователь не найден.");
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException();
            }
        }

        public async Task<LoginResponse> LogInAsync(LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.UserName);
            if (user == null)
            {
                throw new AuthenticationException("Неверные данные для входа или учётная запись временно заблокирована.");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);  
            if (!result.Succeeded)
            {
                throw new AuthenticationException("Неверные данные для входа или учётная запись временно заблокирована.");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtService.CreateToken(user, roles);
            return new LoginResponse
            {
                Token = token
            }; 
        }
    }
}
