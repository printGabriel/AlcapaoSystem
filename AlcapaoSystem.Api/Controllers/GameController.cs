using AlcapaoSystem.Application.DTOs;
using AlcapaoSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlcapaoSystem.Api.Controllers
{
    [ApiController]
    [Route("api/game")]
    [Authorize(Roles = "Administrator")]
    public class GameController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GameController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet("game")]
        public async Task<IActionResult> GetAllAsync()
        {
            var games = await _gameService.GetAllAsync();
            return Ok(games);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var game = await _gameService.GetByIdAsync(id);
            return Ok(game);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] GameRequest request)
        {
            var game = await _gameService.CreateAsync(request);
            return Ok(game);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] GameRequest request)
        {
            var game = await _gameService.UpdateAsync(id, request);
            return Ok(game);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _gameService.DeleteAsync(id);
            return Ok();
        }
    }
}
