using AuthenticateUsingJWT.Models;

namespace AuthenticateUsingJWT.Services.Interface
{
    public interface IJwtTokenGenerator
    {
        Task<(string token, DateTime expiration)> GenerateTokenAsync(ApplicationUser Users);
    }
}
