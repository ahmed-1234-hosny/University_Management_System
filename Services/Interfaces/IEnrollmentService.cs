namespace UMS_MVC.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task RegisterStudentInCoursesAsync(int studentId, int courseId);
        Task RemoveStudentFromCoursesAsync(int studentId, int courseId);
        Task<List<string>> GetStudentCoursesAsync(int studentId);
        Task<List<string>> GetCoursesStudentAsync(int courseId);
    }
}
