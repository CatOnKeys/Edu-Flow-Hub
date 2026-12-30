using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Exceptions;
using EduFlowHub.Application.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EduFlowHub.Application.Services;

namespace EduFlowHub.Infrastructure.Identity
{
    public class AdminUserService : IAdminUserGateway
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ITransactionManager _transactionManager;

        public AdminUserService(
            UserManager<IdentityUser> userManager,
            ITransactionManager transactionManager)
        {
            _userManager = userManager;
            _transactionManager = transactionManager;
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

        public async Task ReplaceRolesAsync(string id, string newRole)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                throw new NotFoundException("Пользователь не найден");
            }

            var roles = await _userManager.GetRolesAsync(user);

            await using var transaction =
                await _transactionManager.BeginTransactionAsync();

            if (roles.Count > 0)
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, roles);

                if (!removeResult.Succeeded)
                {
                    throw new UserOperationException(
                        "Не получилось удалить предыдущие роли");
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

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                throw new UserOperationException("Не удалось удалить пользователя");
            }
        }
    }
}
