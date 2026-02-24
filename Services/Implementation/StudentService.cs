using UMS_MVC.Domain.Entities;
using UMS_MVC.Repositories.Interfaces;
using UMS_MVC.Services.Interfaces;

namespace UMS_MVC.Services.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        public StudentService(IStudentRepository studentRepository) => _repository = studentRepository;

        public async Task<List<Student>> GetAllStudentAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddStudentAsync(Student student)
        {
            await _repository.AddAsync(student);
        }

        public async Task UpdateStudentAsync(Student student)
        {
            await _repository.UpdateAsync(student);
        }

        public async Task DeleteStudentAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
