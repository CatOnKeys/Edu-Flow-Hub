using EduFlowHub.Application.DTOs;

namespace EduFlowHub.Application.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterRequest request);

        Task<LoginResponse> LogInAsync(LoginRequest request);
    }
}