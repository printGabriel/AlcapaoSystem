using AlcapaoSystem.Application.DTOs.Auth;
using AlcapaoSystem.Application.Exceptions;
using AlcapaoSystem.Application.Interfaces.Repositories;
using AlcapaoSystem.Application.Interfaces.Services;
using System.Security.Authentication;

namespace AlcapaoSystem.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUserRepository userRepository,
            IPasswordService passwordService,
            ITokenService tokenService
            )
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _tokenService = tokenService;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetUserByEmailAsync(request.Email);

            if (user is null || !_passwordService.VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new InvalidCredentialsException();
            }

            var token = _tokenService.GenerateToken(user);

            return new LoginResponse
            {
                Token = token.Token,
                ExpiresAt = token.ExpiresAt,
                Name = user.Name,
                Email = user.Email,
                Role = user.Employee?.Role.Name ?? "Customer"
            };
        }
    }
}
