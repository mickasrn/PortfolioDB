using Microsoft.AspNetCore.Mvc;
using SorianoPortfolio.Data;
using SorianoPortfolio.Models;

namespace SorianoPortfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        // GET: /Home/Contact
        public IActionResult Contact()
        {
            return View(new ContactMessage());
        }

        // POST: /Home/Contact
        // This is the full-stack piece: the form now saves to MySQL
        // instead of just sitting there as markup.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage message)
        {
            if (!ModelState.IsValid)
            {
                return View(message);
            }

            message.SubmittedAt = DateTime.Now;
            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();

            TempData["StatusMessage"] = "Thanks! Your message has been received.";
            return RedirectToAction(nameof(Contact));
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
