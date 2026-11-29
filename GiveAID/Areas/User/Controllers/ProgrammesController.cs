using GiveAID.Data;
using GiveAID.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class ProgrammesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProgrammesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var interests = await _context.ProgrammeInterests
                .Include(pi => pi.Programme)
                    .ThenInclude(p => p!.NGO)
                .Where(pi => pi.UserId == userId)
                .OrderByDescending(pi => pi.RegisteredAt)
                .ToListAsync();

            return View(interests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            var interest = await _context.ProgrammeInterests
                .FirstOrDefaultAsync(pi => pi.Id == id && pi.UserId == userId);

            if (interest == null)
            {
                return NotFound();
            }

            if (interest.Status == "Attended")
            {
                TempData["ErrorMessage"] = "Attended programme records cannot be cancelled.";
                return RedirectToAction(nameof(Index));
            }

            _context.ProgrammeInterests.Remove(interest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your volunteer registration has been cancelled.";
            return RedirectToAction(nameof(Index));
        }
    }
}