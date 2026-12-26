using GameDiaryWebApi.Models;
using GameDiaryWebApi.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameDiaryWebApi.Controllers
{
    [Route("roles")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly GamediaryContext _context;
        public RolesController(GamediaryContext context)
        {
            _context = context;
        }
        
    }
}
