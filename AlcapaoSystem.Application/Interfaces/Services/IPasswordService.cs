using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Application.Interfaces.Services
{
    public interface IPasswordService
    {
        string HashPassword(string password);
        bool VerifyPassword(string hashedPassword, string password);
    }
}
