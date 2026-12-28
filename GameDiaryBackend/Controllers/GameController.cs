using GameDiaryBackend.Models;
using GameDiaryBackend.Models.DTO;
using Google.Protobuf.Collections;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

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
        public async Task<IActionResult> NewGame([FromBody] GameListDto? gameListDto)
        {

            if (gameListDto is null)
            {
                return StatusCode(400, new { message = "Nem jött létre a játék" });
            }
            var gameName = gameListDto.GameName?.Trim();
            var developer = gameListDto.Developer?.Trim();
            var genre = gameListDto.Genre?.Trim();

            if (string.IsNullOrWhiteSpace(gameName))
            {
                return StatusCode(400, new { message = "Nincs Játéknév megadva!" });
            }
            if (string.IsNullOrWhiteSpace(developer))
            {
                return StatusCode(400, new { message = "Nincs Fejlesztő megadva!" });
            }
            if (string.IsNullOrWhiteSpace(genre))
            {
                return StatusCode(400, new { message = "Nincs kategória megadva!" });
            }

            if (await _context.Games.AnyAsync(u => u.GameName == gameName))
            {
                return Conflict(new { message = "Ez már van" });
            }
           
            try
            {

                var GameName = new Game
                {

                    GameName = gameListDto.GameName,
                    Genre = gameListDto.Genre,
                    Developer = gameListDto.Developer,
                    ReleaseDate = gameListDto.ReleaseDate,
                };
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
