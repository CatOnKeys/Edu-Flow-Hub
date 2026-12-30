using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Exceptions;

namespace EduFlowHub.Application.Services
{
    public class AuthApplicationService : IAuthService
    {
        private readonly IAuthGateway _authGateway;
        private readonly ITransactionManager _transactionManager;

        public AuthApplicationService(
            IAuthGateway authGateway,
            ITransactionManager transactionManager)
        {
            _authGateway = authGateway;
            _transactionManager = transactionManager;
        }

        public async Task RegisterAsync(RegisterRequest request)
        {
            if (request.Role != "Student" && request.Role != "Teacher")
            {
                throw new RegistrationException(
                    "При регистрации разрешены только роли Student и Teacher.");
            }

            await using var transaction =
                await _transactionManager.BeginTransactionAsync();

            var userId = await _authGateway.CreateUserAsync(
                request.UserName,
                request.Password);

            await _authGateway.AddToRoleAsync(userId, request.Role);

            await transaction.CommitAsync();
        }

        public Task<LoginResponse> LogInAsync(LoginRequest request)
        {
            return _authGateway.LogInAsync(request);
        }
    }
}