using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Exceptions;
using EduFlowHub.Application.Services;
using System.Security.Claims;
using EduFlowHub.API.DTOs;

namespace EduFlowHub.API.Controllers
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

            await using var fileStream = request.File.OpenReadStream();

            var uploadData = new MaterialUploadData
            {
                Title = request.Title,
                OrderNumber = request.OrderNumber,
                MaterialType = request.MaterialType,
                FileStream = fileStream,
                FileName = request.File.FileName,
                FileSize = request.File.Length
            };

            var result = await _service.UploadAsync(courseId, uploadData, userId, isAdmin);
            return Ok(result);
        }

        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("{materialId:int}/download")]
        public async Task<IActionResult> DownloadMaterial(int courseId, int materialId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                throw new AuthenticationException("Пользователь не найден");
            }

            var result = await _service.DownloadMaterial(courseId, materialId, userId, User.IsInRole("Admin"), User.IsInRole("Teacher"), User.IsInRole("Student"));

            return File(result.Stream, result.ContentType, result.FileName);
        }

        [HttpGet]
        [Authorize(Roles = "Student,Teacher,Admin")]
        public async Task<IActionResult> GetByCourse(int courseId, [FromQuery] MaterialQuery query)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                throw new AuthenticationException("Пользователь не найден");
            }

            var result = await _service.GetByCourse(courseId, query, userId, User.IsInRole("Admin"), User.IsInRole("Teacher"), User.IsInRole("Student"));
            return Ok(result);
        }
    }
}
