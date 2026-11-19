using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modsen_Edu.DTOs;
using Modsen_Edu.Services;

namespace Modsen_Edu.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _service;

        public AuthController(AuthService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            await _service.RegisterAsync(request);
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> LogIn(LoginRequest request)
        {
            var response = await _service.LogInAsync(request);
            return Ok(response);
        }

        [Authorize(Roles = "Teacher")]
        [HttpGet("teacher-check")]
        public IActionResult TeacherCheck()
        {
            return Ok("Доступ разрешён");
        }
    }
}
