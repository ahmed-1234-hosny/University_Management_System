using UMS_MVC.Domain.Entities;

namespace UMS_MVC.Services.Interfaces
{
    public interface ICoursesService
    {
        Task<List<Course>> GetAllCoursesAsync();
        Task<Course> GetCoursesByIdAsync(int id);
        Task AddCoursesAsync(Course course);
        Task UpdateCoursesAsync(Course course);
        Task DeleteCoursesAsync(int id);
    }
}
