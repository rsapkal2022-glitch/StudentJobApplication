using StudentJobApplication.DTOs;
using StudentJobApplication.Models;

namespace StudentJobApplication.Interfaces
{
    public interface IStudentRepository
    {
        Task AddAsync(Student student);
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student?> GetByEmailAsync(string emailid);
    }

}
