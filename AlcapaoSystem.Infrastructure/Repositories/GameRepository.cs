using AlcapaoSystem.Application.Interfaces.Repositories;
using AlcapaoSystem.Domain.Entities;
using AlcapaoSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AlcapaoSystem.Infrastructure.Repositories
{
    public sealed class GameRepository : IGameRepository
    {
        private readonly AlcapaoSystemDbContext _context;

        public GameRepository(AlcapaoSystemDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Game>> GetAllAsync()
        {
            return await _context.Games.Where(g => g.IsActive).ToListAsync();
        }

        public async Task<Game?> GetByIdAsync(int id)
        {
            return await _context.Games.Where(g => g.Id == id && g.IsActive).FirstOrDefaultAsync();
        }

        public async Task<Game?> GetByTitleAsync(string title, int? excludeGameId = null)
        {
            return await _context.Games.FirstOrDefaultAsync(x => x.Title == title && (excludeGameId == null || x.Id != excludeGameId));
        }

        public async Task<Game> AddAsync(Game game)
        {
            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();

            return game;
        }

        public async Task UpdateAsync(Game game)
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Game game)
        {
            game.IsActive = false;
            game.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
