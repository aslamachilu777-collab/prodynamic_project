using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using prodynamic_project.Data;
using prodynamic_project.Models;
using System.Linq;
using System.Threading.Tasks;

namespace prodynamic_project.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;
        public StudentsController(AppDbContext context) => _context = context;

        // GET: Students
        public async Task<IActionResult> Index(string search, string filter)
        {
            var query = _context.Students.Include(s => s.Subject).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.StudentName.Contains(search));

            if (!string.IsNullOrEmpty(filter))
            {
                if (filter == "PASS")
                    query = query.Where(s => s.Grade >= 75);
                else if (filter == "FAIL")
                    query = query.Where(s => s.Grade < 75);
            }

            ViewBag.Search = search;
            ViewBag.Filter = filter;

            return View(await query.ToListAsync());
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            // Populate dropdown with subjects
            ViewBag.Subjects = new SelectList(_context.Subjects, "SubjectKey", "SubjectName");
            return View();
        }


        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            // Check if a subject is selected
            if (student.SubjectKey == 0)
            {
                ModelState.AddModelError("SubjectKey", "Please select a subject.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Repopulate dropdown if validation fails
            ViewBag.Subjects = new SelectList(_context.Subjects, "SubjectKey", "SubjectName", student.SubjectKey);
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            ViewBag.Subjects = new SelectList(_context.Subjects, "SubjectKey", "SubjectName", student.SubjectKey);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student updated)
        {
            if (id != updated.StudentKey) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(updated);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Subjects = new SelectList(_context.Subjects, "SubjectKey", "SubjectName", updated.SubjectKey);
            return View(updated);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.Include(s => s.Subject).FirstOrDefaultAsync(s => s.StudentKey == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
