using Microsoft.AspNetCore.Mvc;
using StudentJobApplication.DTOs;
using StudentJobApplication.Interfaces;
using StudentJobApplication.Models;

namespace StudentJobApplication.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task AddStudentAsync(StudentDto s)
        {
            var student = new Student
            {
                FirstName=s.FirstName,
                LastName=s.LastName,
                Email=s.Email,
                DOB=s.DOB,
                PasswordHash=s.PasswordHash,
            };
            await _repo.AddAsync(student);
        }

        public async Task<IEnumerable <Student>> GetAllAsync()
        {
             return await _repo.GetAllAsync();
        }

        public async Task<LoginResponse> LoginAsync(LoginDto dto)
        {
            var student = await _repo.GetByEmailAsync(dto.Email);

            if (student == null)
                return new LoginResponse {
                    Status = false, 
                    Message = "Invalid email or password" 
                };

            if (student.PasswordHash != dto.PasswordHash || student.Email!=dto.Email)   // real apps use hashing
                return new LoginResponse
                {
                    Status = false,
                    Message = "Invalid email or password"
                };

            return new LoginResponse
            {
                Status = true,
                Message = "Logged In successful",
                Student = student
            };
        }
    } 
}
