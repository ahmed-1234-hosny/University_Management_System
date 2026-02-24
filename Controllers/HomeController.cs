using Microsoft.AspNetCore.Mvc;
using UMS_MVC.Services.Interfaces;

namespace UMS_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ICoursesService _coursesService;

        public HomeController(IStudentService studentService, ICoursesService coursesService)
        {
            _studentService = studentService;
            _coursesService = coursesService;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _studentService.GetAllStudentAsync();
            var courses = await _coursesService.GetAllCoursesAsync();
            ViewBag.TotalStudents = students.Count;
            ViewBag.TotalCourses = courses.Count;
            ViewBag.TotalEnrollments = students.Sum(s => s.Enrollments.Count);
            return View();
        }
    }
}
