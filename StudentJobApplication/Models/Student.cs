
using System.ComponentModel.DataAnnotations;

namespace StudentJobApplication.Models
{
    public class Student
    {
        [Key]
        public Guid Id { get; set; }= Guid.NewGuid();
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = null!;
        [Required, MaxLength(100)]
        public string LastName { get; set; }= null!;
        [Required, MaxLength(225)]
        public string Email { get; set; }=null!;
        [Required]
        public DateTime DOB { get; set; }
        [Required]
        public string PasswordHash { get; set; } = null!;
        public DateTime CreatedAt {  get; set; }=DateTime.Now;


    }
}
