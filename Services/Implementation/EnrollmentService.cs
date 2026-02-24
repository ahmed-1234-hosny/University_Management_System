using UMS_MVC.Domain.Entities;
using UMS_MVC.Repositories.Interfaces;
using UMS_MVC.Services.Interfaces;

namespace UMS_MVC.Services.Implementation
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IStudentRepository _studRepo;
        private readonly ICourseRepository _courRepo;
        private readonly IEnrollmentRepository _enrollRepo;

        public EnrollmentService(IStudentRepository srepo, ICourseRepository crepo, IEnrollmentRepository erepo)
        {
            _studRepo = srepo;
            _courRepo = crepo;
            _enrollRepo = erepo;
        }

        public async Task RegisterStudentInCoursesAsync(int studentId, int courseId)
        {
            var stud = await _studRepo.GetByIdAsync(studentId);
            if (stud == null)
                throw new Exception("The Student Is Not Found .... ");

            var cour = await _courRepo.GetByIdAsync(courseId);
            if (cour == null)
                throw new Exception("The Course Is Not Found .... ");

            var enrol = await _enrollRepo.ExistsAsync(studentId, courseId);
            if (enrol)
                throw new Exception("The Student already enrolled in this course .... ");

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
            };
            await _enrollRepo.AddAsync(enrollment);
        }

        public async Task RemoveStudentFromCoursesAsync(int studentId, int courseId)
        {
            var enr = await _enrollRepo.GetAsync(studentId, courseId);
            if (enr == null)
                throw new Exception("The Enrollment Is Not Found ... ");
            await _enrollRepo.RemoveAsync(enr);
        }

        public async Task<List<string>> GetStudentCoursesAsync(int studentId)
        {
            var cour = await _enrollRepo.GetStudentCoursesAsync(studentId);
            return cour.Select(c => c.Title).ToList();
        }

        public async Task<List<string>> GetCoursesStudentAsync(int courseId)
        {
            var stud = await _enrollRepo.GetCourseStudentsAsync(courseId);
            return stud.Select(c => c.Name).ToList();
        }
    }
}
