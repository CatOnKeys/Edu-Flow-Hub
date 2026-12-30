using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Services;
using EduFlowHub.API.DTOs;

namespace EduFlowHub.API.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IAdminUserService _adminUserService;

        public AdminUsersController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] UserQuery query)
        {
            var users = await _adminUserService.GetUsersAsync(query.Page, query.PageSize);
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var result = await _adminUserService.GetUserByIdAsync(id);
            return Ok(result);
        }

        [HttpPut("{id}/role")]
        public async Task<IActionResult> ChangeRole(string id, [FromBody] ChangeUserRoleRequest request)
        {
            await _adminUserService.ChangeRoleAsync(id, request.Role);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _adminUserService.DeleteUserAsync(id);
            return NoContent();
        }
    }
}
