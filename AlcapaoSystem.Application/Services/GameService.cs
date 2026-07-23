using AlcapaoSystem.Application.DTOs;
using AlcapaoSystem.Application.Exceptions;
using AlcapaoSystem.Application.Interfaces.Repositories;
using AlcapaoSystem.Application.Interfaces.Services;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Application.Services
{
    public sealed class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;

        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public async Task<IEnumerable<GameResponse>> GetAllAsync()
        {
            var games = await _gameRepository.GetAllAsync();

            if (!games.Any())
                throw new NotFoundException("Nenhum jogo encontrado.");

            return games.Select(g => new GameResponse
            {
                Id = g.Id,
                Title = g.Title,
                Description = g.Description,
                Author = g.Author,
                Publisher = g.Publisher,
                MinimumPlayers = g.MinimumPlayers,
                MaximumPlayers = g.MaximumPlayers,
                PlayingTimeMinutes = g.PlayingTimeMinutes,
                ReleaseDate = g.ReleaseDate,
                BGGId = g.BGGId
            });
        }

        public async Task<GameResponse> GetByIdAsync(int id)
        {
            var game = await _gameRepository.GetByIdAsync(id);

            if (game is null)
                throw new NotFoundException("Jogo não encontrado.");

            return new GameResponse
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                Author = game.Author,
                Publisher = game.Publisher,
                MinimumPlayers = game.MinimumPlayers,
                MaximumPlayers = game.MaximumPlayers,
                PlayingTimeMinutes = game.PlayingTimeMinutes,
                ReleaseDate = game.ReleaseDate,
                BGGId = game.BGGId
            };
        }

        public async Task<GameResponse> CreateAsync(GameRequest request)
        {
            await ValidateTitleAvailabilityAsync(request.Title);

            var game = await _gameRepository.AddAsync(new Game
            {
                Title = request.Title,
                Description = request.Description,
                Author = request.Author,
                Publisher = request.Publisher,
                MinimumPlayers = request.MinimumPlayers,
                MaximumPlayers = request.MaximumPlayers,
                PlayingTimeMinutes = request.PlayingTimeMinutes,
                ReleaseDate = request.ReleaseDate,
                BGGId = request.BGGId
            });

            return new GameResponse
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                Author = game.Author,
                Publisher = game.Publisher,
                MinimumPlayers = game.MinimumPlayers,
                MaximumPlayers = game.MaximumPlayers,
                PlayingTimeMinutes = game.PlayingTimeMinutes,
                ReleaseDate = game.ReleaseDate,
                BGGId = game.BGGId
            };
        }

        public async Task<GameResponse> UpdateAsync(int id, GameRequest request)
        {
            var game = await _gameRepository.GetByIdAsync(id);

            if (game is null)
                throw new NotFoundException("Jogo não encontrado.");

            await ValidateTitleAvailabilityAsync(request.Title, game.Id);

            game.Title = request.Title;
            game.Description = request.Description;
            game.Author = request.Author;
            game.Publisher = request.Publisher;
            game.MinimumPlayers = request.MinimumPlayers;
            game.MaximumPlayers = request.MaximumPlayers;
            game.PlayingTimeMinutes = request.PlayingTimeMinutes;
            game.ReleaseDate = request.ReleaseDate;
            game.BGGId = request.BGGId;

            await _gameRepository.UpdateAsync(game);

            return new GameResponse
            {
                Id = game.Id,
                Title = request.Title,
                Description = request.Description,
                Author = request.Author,
                Publisher = request.Publisher,
                MinimumPlayers = request.MinimumPlayers,
                MaximumPlayers = request.MaximumPlayers,
                PlayingTimeMinutes = request.PlayingTimeMinutes,
                ReleaseDate = request.ReleaseDate,
                BGGId = request.BGGId
            };
        }

        public async Task DeleteAsync(int id)
        {
            var game = await _gameRepository.GetByIdAsync(id);

            if (game is null)
                throw new NotFoundException("Jogo não encontrado.");

            await _gameRepository.DeleteAsync(game);
        }

        public async Task ValidateTitleAvailabilityAsync(string title, int? excludeGameId = null)
        {
            Game? titleAlreadyExists = await _gameRepository.GetByTitleAsync(title, excludeGameId);

            if (titleAlreadyExists is not null)
            {
                throw new BusinessException("Já existe um jogo cadastrado com este título.");
            }
        }
    }
}
