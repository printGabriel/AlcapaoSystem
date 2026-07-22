using AlcapaoSystem.Application.DTOs.Auth;

namespace AlcapaoSystem.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
}
