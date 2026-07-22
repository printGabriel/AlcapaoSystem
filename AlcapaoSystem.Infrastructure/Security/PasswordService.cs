using AlcapaoSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using AlcapaoSystem.Application.Interfaces.Services;

namespace AlcapaoSystem.Infrastructure.Security
{
    public sealed class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<User> _passwordHasher;

        public PasswordService()
        {
            _passwordHasher = new PasswordHasher<User>();
        }

        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(null!, password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(null!, hashedPassword, password);

            return 
                result == PasswordVerificationResult.Success 
                || result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
