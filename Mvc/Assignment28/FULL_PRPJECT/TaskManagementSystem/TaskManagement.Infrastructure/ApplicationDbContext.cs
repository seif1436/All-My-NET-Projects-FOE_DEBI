using Microsoft.EntityFrameworkCore;
using TaskManagement.Core; 

namespace TaskManagement.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }


        public DbSet<TaskItem> Tasks { get; set; }

    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>(entity =>
            {
                
                entity.Property(e => e.Title).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);

              
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()"); 
            });
        }
    }
}