using GameDiaryWebApi.Models;
using GameDiaryWebApi.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameDiaryWebApi.Controllers
{
    [Route("user")]
    [ApiController]
    public class GameDiaryController : ControllerBase
    {
        private readonly GamediaryContext _context;

        public GameDiaryController(GamediaryContext context)
        {
            _context = context;
        }

        [HttpPost("NewUser")]
        public async Task<IActionResult> NewUser([FromBody] NewUserDto? newUserDto)
        {
            if (newUserDto is null)
            {
                return BadRequest(new { message = "Hiányzó kérésadat." });
            }

            try
            {
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    UserName = newUserDto.UserName,
                    Email = newUserDto.Email,
                    Password = newUserDto.PasswordHash,
                };

                await _context.Users.AddAsync(user);//itt valami szarság van már megint a faszom kivan!
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "OK!!!" });
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(400, new
                {
                    message = "Adatbázis mentési hiba.",
                    detail = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}