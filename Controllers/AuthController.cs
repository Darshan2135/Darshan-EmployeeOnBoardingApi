using EmployeeManagementSequel.Model.Dtos;
using EmployeeManagementSequel.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSequel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public AuthController(
            ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto dto)
        {
            var token =
                await _tokenService.GenerateTokenAsync(dto);

            if (token == null)
            {
                return Unauthorized(
                    "Invalid Username or Password");
            }

            return Ok(new
            {
                Token = token
            });
        }
    }
}