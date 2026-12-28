using GameDiaryBackend.Models;
using GameDiaryBackend.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameDiaryBackend.Controllers
{
    [Route("Games")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private readonly Models.GamediaryContext _context;
        public GameController(Models.GamediaryContext context)
        {
            _context = context;
        }

        [HttpPost("addGame")]
        public async Task<IActionResult> NewGame([FromBody] GameListDto gameListDto)
        {
            try
            {
                var GameName = new Game
                {

                    GameName = gameListDto.GameName,
                    Genre = gameListDto.Genre,
                    Developer = gameListDto.Developer,
                    ReleaseDate = gameListDto.ReleaseDate,

                };
                if (gameListDto is null)
                {
                    return StatusCode(404, new { message = "Nem jött létre a játék", result = GameName });
                }
                await _context.Games.AddAsync(GameName);
                await _context.SaveChangesAsync();
                return StatusCode(201, new { messege = "Gec" });
            }
            catch (Exception e)
            {
                return StatusCode(404, new { message = "Nem sikerült" });
            }
        }
    }
}
