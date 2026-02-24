using Microsoft.AspNetCore.Mvc;
using UMS_MVC.Domain.Entities;
using UMS_MVC.Services.Interfaces;

namespace UMS_MVC.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICoursesService _coursesService;

        public CourseController(ICoursesService coursesService)
        {
            _coursesService = coursesService;
        }

        // GET: /Course
        public async Task<IActionResult> Index()
        {
            var courses = await _coursesService.GetAllCoursesAsync();
            return View(courses);
        }

        // GET: /Course/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var course = await _coursesService.GetCoursesByIdAsync(id);
            if (course == null)
                return NotFound();
            return View(course);
        }

        // GET: /Course/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (ModelState.IsValid)
            {
                await _coursesService.AddCoursesAsync(course);
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: /Course/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _coursesService.GetCoursesByIdAsync(id);
            if (course == null)
                return NotFound();
            return View(course);
        }

        // POST: /Course/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Course course)
        {
            if (ModelState.IsValid)
            {
                await _coursesService.UpdateCoursesAsync(course);
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: /Course/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _coursesService.GetCoursesByIdAsync(id);
            if (course == null)
                return NotFound();
            return View(course);
        }

        // POST: /Course/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _coursesService.DeleteCoursesAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
