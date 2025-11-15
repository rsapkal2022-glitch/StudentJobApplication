using Microsoft.EntityFrameworkCore;
using StudentJobApplication.Models;

namespace StudentJobApplication.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }
        public DbSet<Student> Students { get; set; }
    }
}
