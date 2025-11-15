using System.ComponentModel.DataAnnotations;

namespace StudentJobApplication.DTOs
{
    public class StudentDto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = null!;
        [Required, MaxLength(100)]
        public string LastName { get; set; } = null!;
        [Required, MaxLength(225)]
        public string Email { get; set; } = null!;
        [Required]
        public string PasswordHash { get; set; } = null!;
        [Required]
        public DateTime DOB { get; set; }

    }
}
