namespace StudentJobApplication.Models
{
    public class LoginResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public Student? Student { get; set; }
    }

}
