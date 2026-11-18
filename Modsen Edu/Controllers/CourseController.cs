using Microsoft.AspNetCore.Mvc;
using Modsen_Edu.Services;

namespace Modsen_Edu.Controllers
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
        public async Task<IActionResult> GetCourses()
        {
            var result = await _service.GetPublishedCoursesAsync();
            return Ok(result);
        }
    }
}
