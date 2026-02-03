using CorbettTheGrandApi.Data;
using CorbettTheGrandApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CorbettTheGrandApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserSqlService _sqlService;
        public AuthController(UserSqlService sqlService)
        {
            _sqlService = sqlService;
        }
        // POST api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.PasswordHash))
            {
                return BadRequest(new AuthResponse
                {
                    Success = false,
                    Message = "Email and password are required."
                });
            }

            // 1️⃣ Fetch user by email only
            var userData = await _sqlService.GetUserDataAsync(request.Email);
            if (userData == null)
            {
                return Unauthorized(new AuthResponse
                {
                    Success = false,
                    Message = "Invalid credentials."
                });
            }

            // 2️⃣ Verify password using PasswordHasher
            var hasher = new PasswordHasher<object>();
            var result = hasher.VerifyHashedPassword(null, userData.PasswordHash, request.PasswordHash);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new AuthResponse
                {
                    Success = false,
                    Message = "Invalid credentials."
                });
            }

            // 3️⃣ Generate token (replace with JWT for production)
            var token = Guid.NewGuid().ToString("N");

            return Ok(new AuthResponse
            {
                Success = true,
                Token = token,
                UserName = userData.UserName,
                Message = "Authentication successful."
            });
        }
    }
}