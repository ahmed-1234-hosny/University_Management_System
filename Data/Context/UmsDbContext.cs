using Microsoft.EntityFrameworkCore;
using UMS_MVC.Domain.Entities;
using UMS_MVC.Data.Configuration;

namespace UMS_MVC.Data.Context
{
    public class UmsDbContext : DbContext
    {
        public UmsDbContext(DbContextOptions<UmsDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfiguration(new CourseConfiguration());
            modelBuilder.ApplyConfiguration(new EnrollmentConfiguration());
        }
    }
}
