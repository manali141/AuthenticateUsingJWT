using AuthenticateUsingJWT.DTOs;
using AuthenticateUsingJWT.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticateUsingJWT.Controllers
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

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto register)
        {
            return Ok(await _authService.RegisterAsync(register));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto login)
        {
            return Ok(await _authService.LoginAsync(login));
        }
    }
}
