using System.ComponentModel.DataAnnotations;

namespace GameDiaryWebApi.Models.DTO
{
    public class LoginDto
        (
    [Required] string EmailOrUsername,
    [Required] string Password
        );
    

    
}
