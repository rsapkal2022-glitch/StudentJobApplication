using System.ComponentModel.DataAnnotations;

namespace StudentJobApplication.DTOs
{
    public class LoginDto
    {
        [Required, MaxLength(225)]
        public string Email { get; set; } = null!;
        [Required]
        public string PasswordHash { get; set; } = null!;
    }
}
