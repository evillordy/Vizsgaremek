using System.ComponentModel.DataAnnotations;

namespace GameDiaryWebApi.Models.DTO
{
    public class CreateReviewDto
        (
        [Required] int GameId,
        [Range(1, 10)] int Rating,
        [StringLength(2000)] string? Review,
        DateTime PostTime
        );

    public record ReviewResponseDto
    (
        int Id,
        int GameId,
        int UserId,
        string UserName,
        int Rating,
        string? Comment,
        DateTime CreatedAtUtc
    );

}
