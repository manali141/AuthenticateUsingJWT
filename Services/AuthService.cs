using AuthenticateUsingJWT.DTOs;
using AuthenticateUsingJWT.Models;
using AuthenticateUsingJWT.Services.Interface;
using Microsoft.AspNetCore.Identity;

namespace AuthenticateUsingJWT.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(UserManager<ApplicationUser> userManager, IJwtTokenGenerator jwtTokenGenerator) 
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto loginRequestDto)
        {
            var user = await _userManager.FindByEmailAsync(loginRequestDto.Email);
            if (user == null || !user.IsActive)
            {
                throw new Exception("Invalid Credentials");
            }
            var password = await _userManager.CheckPasswordAsync(user,loginRequestDto.Password);
            if (!password)
                throw new Exception("Invalid Credentials");
            var role = await _userManager.GetRolesAsync(user);
            var (token,expiration) = await _jwtTokenGenerator.GenerateTokenAsync(user);
            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Expiration = expiration,
                Role = role.FirstOrDefault()
            };
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto registerRequestDto)
        {
            var user = new ApplicationUser
            {
                UserName = registerRequestDto.Username,
                Email = registerRequestDto.Email,
                PasswordHash = registerRequestDto.Password,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, registerRequestDto.Password);
            if (!result.Succeeded)
                throw new Exception("User Creation Fail");
            await _userManager.AddToRoleAsync(user, registerRequestDto.Role);
            var (token,expiration) = await _jwtTokenGenerator.GenerateTokenAsync(user);
            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Expiration = expiration,
                Role = registerRequestDto.Role
            };
        }
    }
}
