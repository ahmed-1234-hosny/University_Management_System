using Microsoft.EntityFrameworkCore;
using UMS_MVC.Data.Context;
using UMS_MVC.Domain.Entities;
using UMS_MVC.Repositories.Interfaces;

namespace UMS_MVC.Repositories.Implementation
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly UmsDbContext _cont;
        public EnrollmentRepository(UmsDbContext cont) => _cont = cont;

        public async Task<bool> ExistsAsync(int studentId, int courseId)
        {
            return await _cont.Enrollments
                .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
        }

        public async Task AddAsync(Enrollment enrollment)
        {
            await _cont.Enrollments.AddAsync(enrollment);
            await _cont.SaveChangesAsync();
        }

        public async Task RemoveAsync(Enrollment enrollment)
        {
            _cont.Enrollments.Remove(enrollment);
            await _cont.SaveChangesAsync();
        }

        public async Task<Enrollment?> GetAsync(int studentId, int courseId)
        {
            return await _cont.Enrollments
                .FirstOrDefaultAsync(e =>
                e.StudentId == studentId && e.CourseId == courseId);
        }

        public async Task<List<Course>> GetStudentCoursesAsync(int studentId)
        {
            return await _cont.Enrollments
                .Where(e => e.StudentId == studentId)
                .Select(e => e.Course)
                .ToListAsync();
        }

        public async Task<List<Student>> GetCourseStudentsAsync(int courseId)
        {
            return await _cont.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.Student)
                .ToListAsync();
        }
    }
}
