using AlcapaoSystem.Application.DTOs.Auth;
using AlcapaoSystem.Application.Interfaces.Services;
using AlcapaoSystem.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AlcapaoSystem.Infrastructure.Security
{
    public sealed class TokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;

        public TokenService(IOptions<JwtSettings> options)
        {
            _jwtSettings = options.Value;
        }
        public static class CustomClaims
        {
            public const string UserType = "UserType";
        }

        public TokenResponse GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email)
            };

            if (user.Employee is not null)
            {
                claims.Add(new Claim(CustomClaims.UserType, "Employee"));
                claims.Add(new Claim(ClaimTypes.Role, user.Employee.Role.Name));
            }
            else
                claims.Add(new Claim(CustomClaims.UserType, "Customer"));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                        issuer: _jwtSettings.Issuer,
                        audience: _jwtSettings.Audience,
                        claims: claims,
                        expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
                        signingCredentials: credentials);

            var tokenHandler = new JwtSecurityTokenHandler();

            return new TokenResponse
            {
                Token = tokenHandler.WriteToken(token),
                ExpiresAt = token.ValidTo
            };
        }
    }
}
