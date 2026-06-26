using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SorianoPortfolio.Data;

namespace SorianoPortfolio.Controllers
{
    // Read-only view of whatever has been submitted through /Home/Contact.
    // Demonstrates that the contact form actually persists to MySQL.
    public class MessagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MessagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _context.ContactMessages
                .OrderByDescending(m => m.SubmittedAt)
                .ToListAsync();

            return View(messages);
        }
    }
}
