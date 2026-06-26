using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SorianoPortfolio.Data;
using SorianoPortfolio.Models;

namespace SorianoPortfolio.Controllers
{
    // Full CRUD over the Projects table -- this is the "Work" page on the
    // public site, plus the create/edit/delete actions behind it.
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Projects
        public async Task<IActionResult> Index()
        {
            var vm = new ProjectsPageViewModel
            {
                Projects = await _context.Projects.OrderBy(p => p.Id).ToListAsync(),
                Skills = await _context.Skills.OrderBy(s => s.Id).ToListAsync()
            };

            return View(vm);
        }

        // GET: /Projects/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();

            return View(project);
        }

        // GET: /Projects/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Projects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project project)
        {
            if (ModelState.IsValid)
            {
                _context.Projects.Add(project);
                await _context.SaveChangesAsync();
                TempData["StatusMessage"] = $"\"{project.Title}\" was added.";
                return RedirectToAction(nameof(Index));
            }

            return View(project);
        }

        // GET: /Projects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();

            return View(project);
        }

        // POST: /Projects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Project project)
        {
            if (id != project.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(project);
                    await _context.SaveChangesAsync();
                    TempData["StatusMessage"] = $"\"{project.Title}\" was updated.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Projects.AnyAsync(p => p.Id == id))
                        return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(project);
        }

        // GET: /Projects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();

            return View(project);
        }

        // POST: /Projects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
                TempData["StatusMessage"] = $"\"{project.Title}\" was removed.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
