using GameDiaryBackend.Models;
using GameDiaryBackend.Models.DTO;
using Google.Protobuf.Collections;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using MySql.Data.MySqlClient;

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
                    ReleaseDate = gameListDto.ReleaseDate,//Itt valami nem jó mert ha hozzáadok értéket akkor hibára fut
                };
                await _context.Games.AddAsync(GameName);

                await _context.SaveChangesAsync();
                return StatusCode(201, new { messege = "Hozzáadva a listához!" });
            }
            catch (Exception e)
            {
                return StatusCode(404, new { message = "Nem sikerült a servert elérni." });
            }

        }
        [HttpGet("listAll")]
        public async Task<IActionResult> GetGames()
        {
            try
            {
                var lista = await _context.Games.OrderBy(g => g.GameName).Select(g => new { g.GameName, g.Genre, g.Developer, g.ReleaseDate })
                    .ToListAsync();
                return StatusCode(200, new { message = "A lista: ", result = lista });

            }
            catch (Exception e)
            {
                return StatusCode(400, new { message = "Hiba!" });
            }
        }
        [HttpDelete("DeleteGame{id}")]

        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteGame(int Id)
        {
            var game = await _context.Games.FindAsync(Id);
            if (game is null)
            {
                return StatusCode(404, new { message = "Nincs ilyen Game" });
            }
            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
            return StatusCode(200, new { message = "A törlés sikeres" });
        }
    }
}
