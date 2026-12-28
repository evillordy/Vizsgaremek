using GameDiaryBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameDiaryBackend.Controllers
{
    [Route("user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly GamediaryContext _context;

        public UserController(GamediaryContext context)
        {
            _context = context;
        }

        [HttpPost("NewUser")]
        public async Task<IActionResult> NewUser([FromBody] Models.DTO.NewUserDto? newUserDto)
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
                    Password = newUserDto.Password,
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

