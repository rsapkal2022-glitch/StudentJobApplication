using StudentJobApplication.Data;
using StudentJobApplication.Interfaces;
using StudentJobApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentJobApplication.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _db;
        public StudentRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task AddAsync(Student student)
        {
            await _db.Students.AddAsync(student);
            await _db.SaveChangesAsync();
            return;
        }
        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _db.Students.ToListAsync();
        }

        public async Task<Student?> GetByEmailAsync(string email)
        {
            return await _db.Students.FirstOrDefaultAsync(s=>s.Email ==email);
        }
    }
}
