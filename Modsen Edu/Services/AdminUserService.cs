using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Modsen_Edu.DTOs;
using Modsen_Edu.Exceptions;

namespace Modsen_Edu.Services
{
    public class AdminUserService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AppDbContext _context;

        public AdminUserService(UserManager<IdentityUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<List<UserDTO>> GetUsersAsync(int page, int pageSize)
        {
            var users = await _userManager.Users.AsNoTracking().OrderBy(user => user.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var result = new List<UserDTO>();
            foreach (var user in users)
            {
                UserDTO ud = new UserDTO
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Roles = await _userManager.GetRolesAsync(user)
                };
                result.Add(ud);
            }
            
            return result;
        }

        public async Task<UserDTO> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                throw new NotFoundException("Пользователь не найден");
            }
            
            UserDTO result = new UserDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Roles = await _userManager.GetRolesAsync(user)
            };

            return result;
        }

        public async Task ChangeRoleAsync(string id, string newRole)
        {
            if (newRole != "Student" && newRole != "Teacher")
            {
                throw new UserOperationException("Невозможно изменить роль");
            }

            var user = await _userManager.FindByIdAsync(id);
            if(user == null)
            {
                throw new NotFoundException("Пользователь не найден");
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
            {
                throw new UserOperationException("Невозможно изменить роль");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            if(roles.Count > 0)
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, roles);
                if (!removeResult.Succeeded)
                {
                    throw new UserOperationException("Не получилось удалить предыдущие роли");
                }
                
            }

            var addResult = await _userManager.AddToRoleAsync(user, newRole);
            if (!addResult.Succeeded)
            {
                throw new UserOperationException("Не получилось назначить роль");
            }
            await transaction.CommitAsync();

        }

        public async Task DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                throw new NotFoundException("Пользователь не найден");
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
            {
                throw new UserOperationException("Невозможно удалить пользователя");
            }

            var hasCourses = await _context.Courses.AnyAsync(course => course.AuthorId == id);
            if(hasCourses == true)
            {
                throw new UserOperationException("Невозможно удалить пользователя, у которого есть курсы");
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                throw new UserOperationException("Не удалось удалить пользователя");
            }

        }
    }
}
