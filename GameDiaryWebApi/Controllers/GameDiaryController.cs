using GameDiaryWebApi.Models;
using GameDiaryWebApi.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using Microsoft.EntityFrameworkCore;

namespace GameDiaryWebApi.Controllers
{
    //[Route("api/[controller]")]
   // [ApiController]
   // public class GameDiaryController : ControllerBase
   // {
        //elvileg az async Task a legjobb vezérlő módszer?



   //     [HttpGet]
   //     public async Task<IActionResult>

   // }
    [Route("roles")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly Authuser _context;
        public RolesController(Authuser context)
        {
            _context = context;
        }
        [HttpPost("NewUser")]
        public async Task<IActionResult> NewUser([FromBody] NewUserDto newUserDto)
        {
            var user = new Users
            {
                Id = Guid.NewGuid(), 
                UserName = newUserDto.UserName,
                Email = newUserDto.Email,
                PasswordHash = newUserDto.PasswordHash,
            };
            if (user is null)
            {
                return StatusCode(404, new { message = "WTF?", result = user });
            }
           // await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return StatusCode(201, new { message = "OK!!!"});
        }
    }
}
