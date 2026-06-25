using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentsEFRelations.Models;

namespace StudentsEFRelations.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }
        

       
        public async Task<IActionResult> Index(string searchName, int? majorId, int? mentorId)
        {
            var studentsQuery = _context.Students
                .Include(s => s.Major)
                .Include(s => s.Mentor)
                .Include(s => s.StudentDetails)
                .Include(s => s.Courses)
                .Include(s => s.Mentees)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchName))
            {
                studentsQuery = studentsQuery.Where(s => s.Name.Contains(searchName));
            }

            if (majorId.HasValue)
            {
                studentsQuery = studentsQuery.Where(s => s.MajorId == majorId);
            }

            if (mentorId.HasValue)
            {
                studentsQuery = studentsQuery.Where(s => s.MentorId == mentorId);
            }

            ViewBag.Majors = new SelectList(await _context.Majors.ToListAsync(), "MajorId", "Name", majorId);
            ViewBag.Mentors = new SelectList(await _context.Students.ToListAsync(), "StudentId", "Name", mentorId);
            ViewData["CurrentName"] = searchName;

            return View(await studentsQuery.ToListAsync());
        }

       
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.Major)
                .Include(s => s.Mentor)
                .Include(s => s.StudentDetails)
                .Include(s => s.Courses)
                .FirstOrDefaultAsync(m => m.StudentId == id);

            if (student == null) return NotFound();

            return View(student);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Majors = new SelectList(await _context.Majors.ToListAsync(), "MajorId", "Name");
            ViewBag.Mentors = new SelectList(await _context.Students.ToListAsync(), "StudentId", "Name");
            ViewBag.Courses = await _context.Courses.ToListAsync();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student, string phoneNumber, string address, int[] selectedCourses)
        {
            if (ModelState.IsValid)
            {
                student.StudentDetails = new StudentDetails { PhoneNumber = phoneNumber, Address = address };
                if (selectedCourses != null)
                {
                    student.Courses = await _context.Courses.Where(c => selectedCourses.Contains(c.CourseId)).ToListAsync();
                }
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

       
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.StudentDetails)
                .Include(s => s.Courses)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null) return NotFound();

            ViewBag.Majors = new SelectList(await _context.Majors.ToListAsync(), "MajorId", "Name", student.MajorId);
            ViewBag.Mentors = new SelectList(await _context.Students.ToListAsync(), "StudentId", "Name", student.
                MentorId);
            ViewBag.Courses = await _context.Courses.ToListAsync();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student, string phoneNumber, string address, int[] selectedCourses)
        {
            if (id != student.StudentId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingStudent = await _context.Students
                        .Include(s => s.StudentDetails)
                        .Include(s => s.Courses)
                        .FirstOrDefaultAsync(s => s.StudentId == id);

                    if (existingStudent == null) return NotFound();

                    existingStudent.Name = student.Name;
                    existingStudent.MajorId = student.MajorId;
                    existingStudent.MentorId = student.MentorId;

                    if (existingStudent.StudentDetails != null)
                    {
                        existingStudent.StudentDetails.PhoneNumber = phoneNumber;
                        existingStudent.StudentDetails.Address = address;
                    }
                    else
                    {
                        existingStudent.StudentDetails = new StudentDetails { PhoneNumber = phoneNumber, Address = address };
                    }

                    existingStudent.Courses.Clear();
                    if (selectedCourses != null)
                    {
                        var updatedCourses = await _context.Courses.Where(c => selectedCourses.Contains(c.CourseId)).ToListAsync();
                        foreach (var course in updatedCourses) existingStudent.Courses.Add(course);
                    }

                    _context.Update(existingStudent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Students.Any(e => e.StudentId == student.StudentId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

      
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.Major)
                .FirstOrDefaultAsync(m => m.StudentId == id);

            if (student == null) return NotFound();

            return View(student);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students
                .Include(s => s.StudentDetails)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student != null)
            {
                if (student.StudentDetails != null) _context.Remove(student.StudentDetails);
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}