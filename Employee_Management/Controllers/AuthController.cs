using Employee_Management.DTO;
using Employee_Management.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                var response = new ApiResponse<object>
                {
                    Success = false,
                    Message = "Validation failed"
                };

                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    response.Errors.Add(error.ErrorMessage);
                }

                return BadRequest(response);
            }

            var loginResponse = await _authService.LoginAsync(request);

            if (loginResponse == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid username or password"
                });
            }

            return Ok(new ApiResponse<LoginResponse>
            {
                Success = true,
                Message = "Login successful",
                Data = loginResponse
            });
        }

        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                var response = new ApiResponse<object>
                {
                    Success = false,
                    Message = "Validation failed"
                };

                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    response.Errors.Add(error.ErrorMessage);
                }

                return BadRequest(response);
            }

            var user = await _authService.RegisterAsync(request);

            if (user == null)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Username already exists"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "User registered successfully. Please login.",
                Data = new { user.Username, user.Email }
            });
        }
    }
}
