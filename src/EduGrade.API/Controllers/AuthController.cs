using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduGrade.Application.DTOs.Auth;
using EduGrade.Application.Interfaces;

namespace EduGrade.API.Controllers
{
    public class AuthController : BaseApiController
    {
        private readonly IAuthService _authService;
        private readonly ISystemLogService _logService;

        public AuthController(IAuthService authService, ISystemLogService logService)
        {
            _authService = authService;
            _logService = logService;
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            if (!CurrentUserId.HasValue)
            {
                return Unauthorized();
            }

            var profile = await _authService.GetProfileAsync(CurrentUserId.Value);
            if (profile == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(profile);
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto request)
        {
            if (!CurrentUserId.HasValue)
            {
                return Unauthorized();
            }

            var success = await _authService.UpdateProfileAsync(CurrentUserId.Value, request);
            if (!success.Success)
            {
                await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Update Profile Failed", "Failed to update profile or invalid current password.", ClientIpAddress);
                return BadRequest(new { message = "Failed to update profile. Please verify your current password and that your new email is not in use." });
            }

            await _logService.LogActivityAsync(CurrentUserId, request.Email, "Update Profile Success", "Successfully updated user profile.", ClientIpAddress);
            return Ok(success);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await _authService.LoginAsync(request);
            if (response == null)
            {
                await _logService.LogActivityAsync(null, request.Username, "Login Failed", "Invalid username or password attempt.", ClientIpAddress);
                return Unauthorized(new { message = "Invalid username or password." });
            }

            await _logService.LogActivityAsync(null, response.Data?.Username, "Login Success", $"User logged in with role: {response.Data?.Role}", ClientIpAddress);
            return response.Success ? Ok(response.Data) : BadRequest(response.Message);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto request)
        {
            var response = await _authService.RefreshTokenAsync(request);
            if (!response.Success)
            {
                return Unauthorized(new { message = response.Message });
            }
            return Ok(response.Data);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var success = await _authService.RegisterAsync(request);
            if (!success.Success)
            {
                await _logService.LogActivityAsync(null, request.Username, "Registration Failed", $"Failed registration attempt for role: {request.Role}", ClientIpAddress);
                return BadRequest(new { message = "Registration failed. Username/Email may be taken or parameters are invalid." });
            }

            await _logService.LogActivityAsync(null, request.Username, "Registration Success", $"Successfully registered user with role: {request.Role}", ClientIpAddress);
            return Ok(new { message = "Registration successful." });
        }

        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            await _authService.SeedDefaultDataAsync();
            await _logService.LogActivityAsync(CurrentUserId, CurrentUsername, "Database Seed", "Seeded default claims, roles, and admin user.", ClientIpAddress);
            return Ok(new { message = "Database seeded successfully." });
        }
    }
}
