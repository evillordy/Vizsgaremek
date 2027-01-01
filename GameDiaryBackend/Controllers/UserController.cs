using GameDiaryBackend.Models;
using GameDiaryBackend.Models.DTO;
using GameDiaryBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace GameDiaryBackend.Controllers
{
    [Route("user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly GamediaryContext _context;
        private readonly PasswordHasher _passwordHasher;
        private readonly GenerateToken _generateToken;

        public UserController(GamediaryContext context, PasswordHasher passwordHasher, GenerateToken generateToken)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _generateToken = generateToken;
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
                (var hash, var salt) = _passwordHasher.HashPassword(newUserDto.Password);
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    UserName = newUserDto.UserName,
                    Email = newUserDto.Email,
                    Password = hash,
                    Salt = salt,
                };
            

                await _context.Users.AddAsync(user);             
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


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Models.DTO.LoginDto? loginDto)
        {
            if (loginDto is null || string.IsNullOrWhiteSpace(loginDto.Email) || string.IsNullOrEmpty(loginDto.Password))
            {
                return BadRequest(new { message = "E-mail cím és jelszó megadása kötelező." });
            }
            try
            {
                var normalizedEmail = loginDto.Email.Trim().ToLowerInvariant();

                var user = await _context.Users
                    .Include(u => u.Roles)
                    .SingleOrDefaultAsync(u => u.Email != null && u.Email.ToLower() == normalizedEmail);

                if (user is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen regisztrált fiók." });
                }

                if (string.IsNullOrEmpty(user.Password) || string.IsNullOrEmpty(user.Salt))
                {
                    return StatusCode(401, new { message = "Hibás email vagy jelszó" });
                }

                var isValid = _passwordHasher.Verify(loginDto.Password, user.Password, user.Salt);

                if (!isValid)
                {
                    return StatusCode(401, new { message = "Hibás email vagy jelszó" });
                }

                var newToken = _generateToken.Token(user.Id, user.Email!, user.Roles);
                return StatusCode(200, new { message = "Sikeres bejelentkezés", token = newToken });
            }
            catch (Exception e)
            {
                return StatusCode(400, new { message = e.Message });
            }

        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);

                if (user is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen Felhasználó" });
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "A törölés sikeres!" });
            }

            catch (Exception e)
            {
                return StatusCode(500, new { message = "Szerver oldali hiba" , e.Message});
            }
        }
    }
}
     



