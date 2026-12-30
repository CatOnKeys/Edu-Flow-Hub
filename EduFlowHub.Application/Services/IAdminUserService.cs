using EduFlowHub.Application.DTOs;

namespace EduFlowHub.Application.Services
{
    public interface IAdminUserService
    {
        Task<List<UserDTO>> GetUsersAsync(int page, int pageSize);

        Task<UserDTO> GetUserByIdAsync(string id);

        Task ChangeRoleAsync(string id, string newRole);

        Task DeleteUserAsync(string id);
    }
}