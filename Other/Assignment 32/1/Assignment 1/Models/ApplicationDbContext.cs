using Microsoft.EntityFrameworkCore; 

namespace Assignment_1.Models
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

     
        public DbSet<Course> Courses { get; set; }
    }
}