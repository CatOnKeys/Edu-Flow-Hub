using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using EduFlowHub.Infrastructure.Data;

namespace EduFlowHub.Infrastructure.Data
{
    public class AdminInitializer
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public AdminInitializer(UserManager<IdentityUser> userManager, IConfiguration configuration, AppDbContext context)
        {
            _userManager = userManager;
            _configuration = configuration;
            _context = context;
        }

        public async Task CreateAdminAsync()
        {
            var userName = _configuration["Admin:UserName"];
            var password = _configuration["Admin:Password"];
            if(string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Поля логина и пароля должны быть заполнены");
            }
            var existingUser = await _userManager.FindByNameAsync(userName);
            if(existingUser != null)
            {
                var isAdmin = await _userManager.IsInRoleAsync(existingUser, "Admin");
                if(isAdmin)
                {
                    return;
                }
                if (!isAdmin)
                {
                throw new InvalidOperationException("Админ не найден");
                }
            }
            else
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                IdentityUser user = new IdentityUser();
                user.UserName = userName;
                var createResult = await _userManager.CreateAsync(user, password);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException("Не получилось создать админа");
                }

                var roleResult = await _userManager.AddToRoleAsync(user, "Admin");
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException("Не получилось назначить роль");
                }
                await transaction.CommitAsync();
            }

        }
    }
}
