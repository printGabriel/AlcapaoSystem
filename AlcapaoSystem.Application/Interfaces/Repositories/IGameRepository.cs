using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Application.Interfaces.Repositories
{
    public interface IGameRepository
    {
        Task<IEnumerable<Game>> GetAllAsync();
        Task<Game?> GetByIdAsync(int id);
        Task<Game?> GetByTitleAsync(string title, int? excludeGameId = null);
        Task<Game> AddAsync(Game game);
        Task UpdateAsync(Game game);
        Task DeleteAsync(Game game);
    }
}
