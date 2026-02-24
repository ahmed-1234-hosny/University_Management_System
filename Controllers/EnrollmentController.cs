using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UMS_MVC.Services.Interfaces;

namespace UMS_MVC.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly ICoursesService _coursesService;

        public EnrollmentController(IEnrollmentService enrollmentService,
            IStudentService studentService, ICoursesService coursesService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _coursesService = coursesService;
        }

        // GET: /Enrollment/Register
        public async Task<IActionResult> Register()
        {
            await LoadSelectLists();
            return View();
        }

        // POST: /Enrollment/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int studentId, int courseId)
        {
            try
            {
                await _enrollmentService.RegisterStudentInCoursesAsync(studentId, courseId);
                TempData["Success"] = "تم تسجيل الطالب في الكورس بنجاح";
                return RedirectToAction(nameof(Register));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                await LoadSelectLists();
                return View();
            }
        }

        // GET: /Enrollment/Remove
        public async Task<IActionResult> Remove()
        {
            await LoadSelectLists();
            return View();
        }

        // POST: /Enrollment/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int studentId, int courseId)
        {
            try
            {
                await _enrollmentService.RemoveStudentFromCoursesAsync(studentId, courseId);
                TempData["Success"] = "تم إلغاء تسجيل الطالب من الكورس بنجاح";
                return RedirectToAction(nameof(Remove));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                await LoadSelectLists();
                return View();
            }
        }

        // GET: /Enrollment/StudentCourses/5
        public async Task<IActionResult> StudentCourses(int studentId)
        {
            var student = await _studentService.GetStudentByIdAsync(studentId);
            if (student == null)
                return NotFound();

            var courses = await _enrollmentService.GetStudentCoursesAsync(studentId);
            ViewBag.StudentName = student.Name;
            ViewBag.StudentId = studentId;
            return View(courses);
        }

        // GET: /Enrollment/CourseStudents/5
        public async Task<IActionResult> CourseStudents(int courseId)
        {
            var course = await _coursesService.GetCoursesByIdAsync(courseId);
            if (course == null)
                return NotFound();

            var students = await _enrollmentService.GetCoursesStudentAsync(courseId);
            ViewBag.CourseTitle = course.Title;
            ViewBag.CourseId = courseId;
            return View(students);
        }

        private async Task LoadSelectLists()
        {
            var students = await _studentService.GetAllStudentAsync();
            var courses = await _coursesService.GetAllCoursesAsync();
            ViewBag.Students = new SelectList(students, "Id", "Name");
            ViewBag.Courses = new SelectList(courses, "Id", "Title");
        }
    }
}
