using Microsoft.AspNetCore.Mvc;
using StudentJobApplication.Data;
using StudentJobApplication.DTOs;
using StudentJobApplication.Interfaces;
using StudentJobApplication.Models;

namespace StudentJobApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class StudentController : Controller
    {
        private readonly IStudentService _service;
        public StudentController(IStudentService service)
        {
            _service = service;
        }

      
        [HttpPost("register-student")]
        public async Task<IActionResult> RegisterStudentAsync([FromBody] StudentDto dto)
        {
            try 
            { 
                if (!ModelState.IsValid)
                return BadRequest(ModelState);
                await _service.AddStudentAsync(dto);

                return Ok(new
                {
                    Message = "Student Register Successfully",
                    Status = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);  // ✅ Send REAL ERROR to frontend
            }
        }
        [HttpPost("login")]

        public async Task<IActionResult> LoginStudentAsync([FromBody] LoginDto dto)
        {
            try
            {
                if(!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _service.LoginAsync(dto);
                if (!result.Status)
                    return Unauthorized(new { Message = result.Message, Status = false });

                return Ok(new { Message = result.Message, Status = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _service.GetAllAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }            
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
