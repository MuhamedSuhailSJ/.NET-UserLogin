// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc; 
using UserLogin.Modal.DTOs;
using UserLogin.Services;

namespace ResetPasswordApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // URL will be: api/auth
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        // Dependency Injection
        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("reset-password")]
        public IActionResult ResetPassword([FromBody] ResetPasswordRequestDto request)
        {
            var result = _userService.ResetPassword(request);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}