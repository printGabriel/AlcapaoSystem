using AlcapaoSystem.Application.Interfaces.Repositories;
using AlcapaoSystem.Domain.Entities;
using AlcapaoSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AlcapaoSystem.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AlcapaoSystemDbContext _context;

        public UserRepository(AlcapaoSystemDbContext context) { _context = context; }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.Employee)
                .ThenInclude(e => e.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetForUpdateByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Employee)
                .ThenInclude(e => e.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddAsync(User user)
        {
            await _context.AddAsync(user);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Update(user);

            await _context.SaveChangesAsync();
        }
    }
}
