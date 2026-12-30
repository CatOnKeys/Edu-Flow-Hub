using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using EduFlowHub.Infrastructure.Data;

namespace EduFlowHub.Infrastructure.Data
{
    public class TestUsersInitializer
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public TestUsersInitializer(UserManager<IdentityUser> userManager, AppDbContext context, IConfiguration configuration)
        {
            _userManager = userManager;
            _context = context;
            _configuration = configuration;
        }

        public async Task CreateTestUsersAsync()
        {
            if (!_configuration.GetValue<bool>("TestUsers:Enabled"))
            {
                return;
            }

            await CreateUserAsync("teststudent", "Student123!", "Student");
            await CreateUserAsync("testteacher", "Teacher123!", "Teacher");
        }

        private async Task CreateUserAsync(string userName, string password, string role)
        {
            var existingUser = await _userManager.FindByNameAsync(userName);
            if (existingUser != null)
            {
                if (!await _userManager.IsInRoleAsync(existingUser, role))
                {
                    throw new InvalidOperationException($"Пользователь {userName} уже существует, но не имеет роли {role}.");
                }
                return;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            var user = new IdentityUser
            {
                UserName = userName
            };

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"Не получилось создать тестового пользователя {userName}");
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException($"Не получилось назначить роль пользователю {userName}");
            }

            await transaction.CommitAsync();
        }
    }
}