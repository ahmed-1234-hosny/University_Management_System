using UMS_MVC.Domain.Entities;
using UMS_MVC.Repositories.Interfaces;
using UMS_MVC.Services.Interfaces;

namespace UMS_MVC.Services.Implementation
{
    public class CoursesService : ICoursesService
    {
        private readonly ICourseRepository _repositoryC;
        public CoursesService(ICourseRepository courseRepository) => _repositoryC = courseRepository;

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await _repositoryC.GetAllAsync();
        }

        public async Task<Course> GetCoursesByIdAsync(int id)
        {
            return await _repositoryC.GetByIdAsync(id);
        }

        public async Task AddCoursesAsync(Course course)
        {
            await _repositoryC.AddAsync(course);
        }

        public async Task UpdateCoursesAsync(Course course)
        {
            await _repositoryC.UpdateAsync(course);
        }

        public async Task DeleteCoursesAsync(int id)
        {
            var HS = await _repositoryC.HasEnrollmentsAsync(id);
            if (HS)
                throw new Exception("لا يمكن حذف كورس عليه طلاب مسجلين");
            await _repositoryC.DeleteAsync(id);
        }
    }
}
