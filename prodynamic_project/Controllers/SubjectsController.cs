using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prodynamic_project.Data;
using prodynamic_project.Models;
using System.Threading.Tasks;


namespace prodynamic_project.Controllers
{
    public class SubjectsController : Controller
    {
        private readonly AppDbContext _context;
        public SubjectsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var subjects = await _context.Subjects.ToListAsync();
            return View(subjects);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject subject)
        {
            if (ModelState.IsValid)
            {
                _context.Subjects.Add(subject);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(subject);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return NotFound();
            return View(subject);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Subject updated)
        {
            if (id != updated.SubjectKey) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(updated);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(updated);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return NotFound();
            return View(subject);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
