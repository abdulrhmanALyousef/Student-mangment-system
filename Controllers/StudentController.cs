using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrackAttend.Data;
using TrackAttend.Models;

namespace TrackAttend.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Student
        public async Task<IActionResult> Index(string searchClass = "")
        {
            var students = _context.Students.AsQueryable();

            if (!string.IsNullOrEmpty(searchClass))
            {
                students = students.Where(s => s.Class.Contains(searchClass));
            }

            var result = await students.OrderBy(s => s.Class).ThenBy(s => s.Name).ToListAsync();
            return View(result);
        }

        // GET: Student/Manage/5
        public async Task<IActionResult> Manage(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students
                .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.StudentID == id);

            if (student == null)
                return NotFound();

            var allCourses = await _context.Courses.ToListAsync();
            var enrolledCourseIds = student.StudentCourses.Select(sc => sc.CourseID).ToList();
            var availableCourses = allCourses.Where(c => !enrolledCourseIds.Contains(c.CourseID)).ToList();

            ViewBag.Student = student;
            ViewBag.EnrolledCourses = student.StudentCourses.Select(sc => sc.Course).ToList();
            ViewBag.AvailableCourses = availableCourses;

            return View();
        }

        // POST: Student/EnrollCourse
        [HttpPost]
        public async Task<IActionResult> EnrollCourse(int studentID, int courseID)
        {
            var existingEnrollment = await _context.StudentCourses
                .FirstOrDefaultAsync(sc => sc.StudentID == studentID && sc.CourseID == courseID);

            if (existingEnrollment == null)
            {
                var enrollment = new StudentCourse
                {
                    StudentID = studentID,
                    CourseID = courseID,
                    EnrolledAt = DateTime.Now
                };
                _context.Add(enrollment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Manage), new { id = studentID });
        }

        // POST: Student/RemoveCourse
        [HttpPost]
        public async Task<IActionResult> RemoveCourse(int studentID, int courseID)
        {
            var enrollment = await _context.StudentCourses
                .FirstOrDefaultAsync(sc => sc.StudentID == studentID && sc.CourseID == courseID);

            if (enrollment != null)
            {
                _context.StudentCourses.Remove(enrollment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Manage), new { id = studentID });
        }

        // GET: Student/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Class,ContactInfo")] Student student)
        {
            if (ModelState.IsValid)
            {
                student.CreatedAt = DateTime.Now;
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Student/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: Student/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StudentID,Name,Class,ContactInfo")] Student student)
        {
            if (id != student.StudentID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Student/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(m => m.StudentID == id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: Student/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
