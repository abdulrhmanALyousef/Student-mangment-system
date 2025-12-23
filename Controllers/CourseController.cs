using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrackAttend.Data;
using TrackAttend.Models;

namespace TrackAttend.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Course
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses.ToListAsync();
            return View(courses);
        }

        // GET: Course/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CourseName,Description,Instructor")] Course course)
        {
            if (ModelState.IsValid)
            {
                course.CreatedAt = DateTime.Now;
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(AddStudents), new { id = course.CourseID });
            }
            return View(course);
        }

        // GET: Course/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: Course/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CourseID,CourseName,Description,Instructor")] Course course)
        {
            if (id != course.CourseID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Course/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var course = await _context.Courses.FirstOrDefaultAsync(m => m.CourseID == id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: Course/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Course/AddStudents/5
        public async Task<IActionResult> AddStudents(int? id)
        {
            if (id == null)
                return NotFound();

            var course = await _context.Courses
                .Include(c => c.StudentCourses)
                .FirstOrDefaultAsync(c => c.CourseID == id);

            if (course == null)
                return NotFound();

            var allStudents = await _context.Students.ToListAsync();
            var enrolledStudentIds = course.StudentCourses.Select(sc => sc.StudentID).ToList();

            ViewBag.Course = course;
            ViewBag.EnrolledStudentIds = enrolledStudentIds;
            return View(allStudents);
        }

        // POST: Course/AddStudents/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudents(int id, [FromForm] List<int> selectedStudents)
        {
            var course = await _context.Courses
                .Include(c => c.StudentCourses)
                .FirstOrDefaultAsync(c => c.CourseID == id);

            if (course == null)
                return NotFound();

            selectedStudents = selectedStudents ?? new List<int>();

            // Get currently enrolled students
            var currentEnrollments = course.StudentCourses.Select(sc => sc.StudentID).ToList();

            // Add new enrollments
            foreach (var studentId in selectedStudents.Where(s => !currentEnrollments.Contains(s)))
            {
                var enrollment = new StudentCourse
                {
                    StudentID = studentId,
                    CourseID = id,
                    EnrolledAt = DateTime.Now
                };
                _context.Add(enrollment);
            }

            // Remove un-selected enrollments
            foreach (var studentId in currentEnrollments.Where(s => !selectedStudents.Contains(s)))
            {
                var enrollment = course.StudentCourses.FirstOrDefault(sc => sc.StudentID == studentId);
                if (enrollment != null)
                    _context.Remove(enrollment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Course/EnrollStudent/5
        public async Task<IActionResult> EnrollStudent(int? id)
        {
            if (id == null)
                return NotFound();

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            var enrolledStudents = await _context.StudentCourses
                .Where(sc => sc.CourseID == id)
                .Include(sc => sc.Student)
                .ToListAsync();

            var allStudents = await _context.Students.ToListAsync();
            var availableStudents = allStudents
                .Where(s => !enrolledStudents.Any(es => es.StudentID == s.StudentID))
                .ToList();

            ViewBag.Course = course;
            ViewBag.EnrolledStudents = enrolledStudents;
            return View(availableStudents);
        }

        // POST: Course/EnrollStudent/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnrollStudent(int id, [Bind("StudentID")] int studentID)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            var student = await _context.Students.FindAsync(studentID);
            if (student == null)
                return NotFound();

            // Check if student is already enrolled
            var existing = await _context.StudentCourses
                .FirstOrDefaultAsync(sc => sc.StudentID == studentID && sc.CourseID == id);

            if (existing == null)
            {
                var enrollment = new StudentCourse
                {
                    StudentID = studentID,
                    CourseID = id,
                    EnrolledAt = DateTime.Now
                };
                _context.Add(enrollment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(EnrollStudent), new { id });
        }

        // POST: Course/RemoveStudent
        [HttpPost]
        public async Task<IActionResult> RemoveStudent(int courseID, int studentID)
        {
            var enrollment = await _context.StudentCourses
                .FirstOrDefaultAsync(sc => sc.CourseID == courseID && sc.StudentID == studentID);

            if (enrollment != null)
            {
                _context.StudentCourses.Remove(enrollment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(EnrollStudent), new { id = courseID });
        }
    }
}
