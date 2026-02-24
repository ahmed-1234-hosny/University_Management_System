using UMS_MVC.Domain.Entities;

namespace UMS_MVC.Repositories.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();
        Task<Course> GetByIdAsync(int id);
        Task AddAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(int id);
        Task<bool> HasEnrollmentsAsync(int courseId);
    }
}
