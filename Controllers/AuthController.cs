using BookApi.DTOs.UserDTOs;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(
            IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterUserDto dto)
        {
            await _authService.RegisterAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created);
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(
            LoginDto dto)
        {
            var response =
                await _authService.LoginAsync(dto);

            return Ok(response);
        }
    }
}