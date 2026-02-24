using UMS_MVC.Domain.Entities;

namespace UMS_MVC.Repositories.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<bool> ExistsAsync(int studentId, int courseId);
        Task AddAsync(Enrollment enrollment);
        Task RemoveAsync(Enrollment enrollment);
        Task<Enrollment?> GetAsync(int studentId, int courseId);
        Task<List<Course>> GetStudentCoursesAsync(int studentId);
        Task<List<Student>> GetCourseStudentsAsync(int courseId);
    }
}
