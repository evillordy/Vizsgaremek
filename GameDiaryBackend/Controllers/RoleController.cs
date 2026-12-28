using GameDiaryBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameDiaryBackend.Controllers
{
    [Route("roles")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly GamediaryContext _context;
        public RoleController(GamediaryContext context)
        {
            _context = context;
        }
        [HttpPost("newRole")]
        public async Task<IActionResult> NewRole([FromBody] Models.DTO.NewRoleDto newRoleDto)
        {
            try
            {
                var role = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = newRoleDto.UserName,

                };

                if (role is null)
                {
                    return StatusCode(404, new { message = "Nothing happend", result = role, });
                }

                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Done", result = role });
            }
            catch (Exception e)
            {
                if (e.Message.Contains("Could not save changes. Please configure your entity"))
                {
                    return StatusCode(400, new { message = "Already existing", error = e.InnerException?.Message ?? e.Message });
                }

                return StatusCode(500, new { message = "Server Error", error = e.InnerException?.Message ?? e.Message });

            }
        }
    }
}
