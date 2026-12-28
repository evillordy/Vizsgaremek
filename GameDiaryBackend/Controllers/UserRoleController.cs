using GameDiaryBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameDiaryBackend.Controllers
{
    [Route("userrole")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly Models.GamediaryContext _context;
        public UserRoleController(GamediaryContext context)
        {
            _context = context;
        }
        [HttpPost("assignRole")]
        public async Task<IActionResult> AssignRole([FromBody]Models.DTO.AssignRole assignRole)
        {
            try
            {
                var user = await _context.Users.Include(u => u.Roles)
                    .SingleOrDefaultAsync(u => u.Id == assignRole.UserId);
                var role = await _context.Roles.FindAsync(assignRole.RoleId);
                if (user is null || role is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen felhasználó vagy jog" });
                }
                var isValid = user.Roles.Any(r => r.Id == assignRole.RoleId);
                if (isValid)
                {
                    return StatusCode(409, new { message = "Ez már létezik." });
                }

                user.Roles.Add(role);
                await _context.SaveChangesAsync();
                return StatusCode(201, new { message = "Sikeres jogusultság kiosztás!" });
            }
            catch (Exception e)
            {
                return StatusCode(400, new {message = e.Message});
            }
                
        }
    }
}
