using EduFlowHub.Application.DTOs;

namespace EduFlowHub.Application.Services
{
    public interface IAuthGateway
    {
        Task<string> CreateUserAsync(string userName, string password);

        Task AddToRoleAsync(string userId, string role);

        Task<LoginResponse> LogInAsync(LoginRequest request);
    }
}