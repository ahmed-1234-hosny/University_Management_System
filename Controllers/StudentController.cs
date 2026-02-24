using Microsoft.AspNetCore.Mvc;
using UMS_MVC.Domain.Entities;
using UMS_MVC.Domain.Enums;
using UMS_MVC.Services.Interfaces;

namespace UMS_MVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: /Student
        public async Task<IActionResult> Index()
        {
            var students = await _studentService.GetAllStudentAsync();
            return View(students);
        }

        // GET: /Student/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
                return NotFound();
            return View(student);
        }

        // GET: /Student/Create
        public IActionResult Create()
        {
            ViewBag.StatusList = Enum.GetValues(typeof(StudentStatus)).Cast<StudentStatus>();
            return View();
        }

        // POST: /Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                await _studentService.AddStudentAsync(student);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.StatusList = Enum.GetValues(typeof(StudentStatus)).Cast<StudentStatus>();
            return View(student);
        }

        // GET: /Student/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
                return NotFound();
            ViewBag.StatusList = Enum.GetValues(typeof(StudentStatus)).Cast<StudentStatus>();
            return View(student);
        }

        // POST: /Student/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                await _studentService.UpdateStudentAsync(student);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.StatusList = Enum.GetValues(typeof(StudentStatus)).Cast<StudentStatus>();
            return View(student);
        }

        // GET: /Student/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
                return NotFound();
            return View(student);
        }

        // POST: /Student/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _studentService.DeleteStudentAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
