using System.ComponentModel.DataAnnotations;

namespace GameDiaryWebApi.Models.DTO
{
    public record RegisterDto
        (
        [Required, StringLength(50, MinimumLength = 1)] string Username,
        [Required, EmailAddress, StringLength(100)] string Email,
        [Required, StringLength(100, MinimumLength = 4)] string Password
        );
 

    
}
