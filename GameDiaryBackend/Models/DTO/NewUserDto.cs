using System.ComponentModel.DataAnnotations;

namespace GameDiaryBackend.Models.DTO
{
    public class NewUserDto
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Anonymus Maximus try again!")]
        [MaxLength(50, ErrorMessage = "50+ character? Really?")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "No Email? Really?")]
        [EmailAddress(ErrorMessage = "Is this looks like an email adress to you?")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "No Password ? Really? ")]
        [MinLength(8, ErrorMessage = "Weak Password Try again!")]
        [Compare(nameof(Password), ErrorMessage = "Password Mismatch!")]
        public string? Password { get; set; }

    }
}
