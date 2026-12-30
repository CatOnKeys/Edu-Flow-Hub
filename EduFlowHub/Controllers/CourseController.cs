using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Exceptions;
using EduFlowHub.Application.Services;
using System.Security.Claims;

namespace EduFlowHub.API.Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CourseController : ControllerBase
    {
        private readonly CourseService _service;

        public CourseController(CourseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses([FromQuery] CourseQuery query)
        {
            var result = await _service.GetPublishedCoursesAsync(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var result = await _service.GetPublishedCourseByIdAsync(id);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateCourse(CreateCourseRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                throw new AuthenticationException("Невозможно создать курс");
            }
            var result = await _service.CreateCourseAsync(request, userId);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> EditCourse(int id, UpdateCourseRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                throw new AuthenticationException("Невозможно редактировать курс");
            }
            var isAdmin = User.IsInRole("Admin");
            var result = await _service.UpdateCourseAsync(id, request, userId, isAdmin);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                throw new AuthenticationException("Невозможно удалить курс");
            }
            var isAdmin = User.IsInRole("Admin");
            await _service.DeleteCourseAsync(id, userId, isAdmin);
            return NoContent();
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpGet("manage")]
        public async Task<IActionResult> GetManagableCourses()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                throw new AuthenticationException("Невозможно получить курсы");
            }
            var isAdmin = User.IsInRole("Admin");
            var result = await _service.GetManagableCoursesAsync(userId, isAdmin);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, ChangeCourseStatusRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                throw new AuthenticationException("Вы не можете изменить статус");
            }
            var isAdmin = User.IsInRole("Admin");
            var result = await _service.ChangeCourseStatusAsync(id, request, userId, isAdmin);
            return Ok(result);
        }

        [Authorize(Roles = "Student")]
        [HttpPost("{id:int}/enrollments")]
        public async Task<IActionResult> EnrollOnCourse(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                throw new AuthenticationException("Вы не можете записаться на курс");
            }
            await _service.EnrollOnCourseAsync(id, userId);
            return NoContent();
        }
    }
}
