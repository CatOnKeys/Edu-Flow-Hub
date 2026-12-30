using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Exceptions;
using EduFlowHub.Application.Repositories;

namespace EduFlowHub.Application.Services
{
    public class AdminUserApplicationService : IAdminUserService
    {
        private readonly IAdminUserGateway _adminUserGateway;
        private readonly ICourseRepository _courseRepository;

        public AdminUserApplicationService(
            IAdminUserGateway adminUserGateway,
            ICourseRepository courseRepository)
        {
            _adminUserGateway = adminUserGateway;
            _courseRepository = courseRepository;
        }

        public Task<List<UserDTO>> GetUsersAsync(int page, int pageSize)
        {
            return _adminUserGateway.GetUsersAsync(page, pageSize);
        }

        public Task<UserDTO> GetUserByIdAsync(string id)
        {
            return _adminUserGateway.GetUserByIdAsync(id);
        }

        public async Task ChangeRoleAsync(string id, string newRole)
        {
            if (newRole != "Student" && newRole != "Teacher")
            {
                throw new UserOperationException("Невозможно изменить роль");
            }

            var user = await _adminUserGateway.GetUserByIdAsync(id);

            if (user.Roles.Contains("Admin"))
            {
                throw new UserOperationException("Невозможно изменить роль");
            }

            await _adminUserGateway.ReplaceRolesAsync(id, newRole);
        }

        public async Task DeleteUserAsync(string id)
        {
            var user = await _adminUserGateway.GetUserByIdAsync(id);

            if (user.Roles.Contains("Admin"))
            {
                throw new UserOperationException(
                    "Невозможно удалить пользователя");
            }

            var hasCourses = await _courseRepository.HasCoursesByAuthorAsync(id);

            if (hasCourses)
            {
                throw new UserOperationException(
                    "Невозможно удалить пользователя, у которого есть курсы");
            }

            await _adminUserGateway.DeleteUserAsync(id);
        }
    }
}