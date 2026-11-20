using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modsen_Edu.DTOs;
using Modsen_Edu.Exceptions;
using Modsen_Edu.Services;
using System.Security.Claims;

namespace Modsen_Edu.Controllers
{
    [ApiController]
    [Route("api/courses/{courseId:int}/materials")]
    public class MaterialController : ControllerBase
    {
        private readonly MaterialService _service;

        public MaterialController(MaterialService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        public async Task<IActionResult> AddMAterial(int courseId, [FromForm] UploadMaterialRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (userId == null)
            {
                throw new AuthenticationException("Не удалось определить пользователя");
            }

            var result = await _service.UploadAsync(courseId, request, userId, isAdmin);
            return Ok(result);
        }
    }
}
