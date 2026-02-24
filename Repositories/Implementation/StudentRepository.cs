using Microsoft.EntityFrameworkCore;
using UMS_MVC.Data.Context;
using UMS_MVC.Domain.Entities;
using UMS_MVC.Repositories.Interfaces;

namespace UMS_MVC.Repositories.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        private readonly UmsDbContext _dbContext;
        public StudentRepository(UmsDbContext dbContext) => _dbContext = dbContext;

        public async Task<List<Student>> GetAllAsync()
        {
            return await _dbContext.Students
                .Include(s => s.Enrollments)
                .ThenInclude(s => s.Course)
                .ToListAsync();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            return await _dbContext.Students
               .Include(s => s.Enrollments)
               .ThenInclude(e => e.Course)
               .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(Student student)
        {
            await _dbContext.Students.AddAsync(student);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            _dbContext.Students.Update(student);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var s = await _dbContext.Students.FindAsync(id);
            if (s != null)
            {
                _dbContext.Students.Remove(s);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
