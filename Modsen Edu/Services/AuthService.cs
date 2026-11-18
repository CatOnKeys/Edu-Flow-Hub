using Microsoft.AspNetCore.Identity;
using Modsen_Edu.DTOs;
using Modsen_Edu.Exceptions;

namespace Modsen_Edu.Services
{
    public class AuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AppDbContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly JwtService _jwtService;

        public AuthService(UserManager<IdentityUser> userManager, AppDbContext context, SignInManager<IdentityUser> signInManager, JwtService jwtService)
        {
            _userManager = userManager;
            _context = context;
            _signInManager = signInManager;
            _jwtService = jwtService;
        }

        public async Task RegisterAsync(RegisterRequest request)
        {
            if (request.Role != "Student" && request.Role != "Teacher")
            {
                throw new RegistrationException( "При регистрации разрешены только роли Student и Teacher.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            IdentityUser user = new IdentityUser();
            user.UserName = request.UserName;

            var createResult = await _userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                var message = string.Join("; ", createResult.Errors.Select(error => error.Description));

                throw new RegistrationException(message);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, request.Role);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException();
            }
            await transaction.CommitAsync();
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
