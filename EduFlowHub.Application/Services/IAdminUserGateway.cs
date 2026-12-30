using EduFlowHub.Application.DTOs;

namespace EduFlowHub.Application.Services
{
    public interface IAdminUserGateway
    {
        Task<List<UserDTO>> GetUsersAsync(int page, int pageSize);

        Task<UserDTO> GetUserByIdAsync(string id);

        Task ReplaceRolesAsync(string id, string newRole);

        Task DeleteUserAsync(string id);
    }
}