using GameDiaryBackend.Models;
using GameDiaryBackend.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameDiaryBackend.Controllers
{
    [Route("Review")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        public readonly GamediaryContext _context;
        public ReviewController(GamediaryContext context)
        {
            _context =context;
        }
       /* [HttpPost("NewReview")]
        public async Task<IActionResult> NewReview([FromBody] NewReviewDto newReviewDto)
        {

        }
       */
    }
}
