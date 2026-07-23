using AlcapaoSystem.Application.DTOs;

namespace AlcapaoSystem.Application.Interfaces.Services
{
    public interface IGameService
    {
        Task<IEnumerable<GameResponse>> GetAllAsync();
        Task<GameResponse> GetByIdAsync(int id);
        Task<GameResponse> CreateAsync(GameRequest request);
        Task<GameResponse> UpdateAsync(int id, GameRequest request);
        Task DeleteAsync(int id);
    }
}
