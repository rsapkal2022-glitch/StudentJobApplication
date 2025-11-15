using Microsoft.AspNetCore.Identity.Data;
using StudentJobApplication.DTOs;
using StudentJobApplication.Models;

namespace StudentJobApplication.Interfaces
{
    public interface IStudentService
    {
        Task AddStudentAsync(StudentDto student);
        Task<IEnumerable<Student>> GetAllAsync();
        Task<LoginResponse> LoginAsync(LoginDto dto);
    }
}
