using Microsoft.EntityFrameworkCore;
using UMS_MVC.Data.Context;
using UMS_MVC.Domain.Entities;
using UMS_MVC.Repositories.Interfaces;

namespace UMS_MVC.Repositories.Implementation
{
    public class CourseRepository : ICourseRepository
    {
        private readonly UmsDbContext _dbContext;
        public CourseRepository(UmsDbContext dbContext) => _dbContext = dbContext;

        public async Task<List<Course>> GetAllAsync()
        {
            return await _dbContext.Courses
                .Include(s => s.Enrollments)
                .ToListAsync();
        }

        public async Task<Course> GetByIdAsync(int id)
        {
            return await _dbContext.Courses
               .Include(s => s.Enrollments)
               .ThenInclude(e => e.Student)
               .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(Course course)
        {
            await _dbContext.Courses.AddAsync(course);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            _dbContext.Courses.Update(course);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var s = await _dbContext.Courses.FindAsync(id);
            if (s != null)
            {
                _dbContext.Courses.Remove(s);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<bool> HasEnrollmentsAsync(int courseId)
        {
            return await _dbContext.Enrollments
                .AnyAsync(e => e.CourseId == courseId);
        }
    }
}
