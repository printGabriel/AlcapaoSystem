using AlcapaoSystem.Application.DTOs.Auth;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Application.Interfaces.Services
{
    public interface ITokenService
    {
        TokenResponse GenerateToken(User user); 
    }
}
