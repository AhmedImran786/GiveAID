using GiveAID.Data;
using GiveAID.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Controllers
{
    public class ProgrammesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProgrammesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? search, string? status, int? ngoId)
        {
            var query = _context.Programmes
                .Include(p => p.NGO)
                .Include(p => p.ProgrammeInterests)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p =>
                    p.Title.Contains(term) ||
                    p.ShortDescription.Contains(term) ||
                    p.Location.Contains(term) ||
                    (p.NGO != null && p.NGO.Name.Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                query = query.Where(p => p.Status == status);
            }

            if (ngoId.HasValue)
            {
                query = query.Where(p => p.NGOId == ngoId.Value);
            }

            ViewBag.SearchTerm = search;
            ViewBag.SelectedStatus = status ?? "All";
            ViewBag.SelectedNgoId = ngoId;
            ViewBag.NGOs = await _context.NGOs.Where(n => n.IsActive).OrderBy(n => n.Name).ToListAsync();

            var programmes = await query
                .OrderByDescending(p => p.Status == "Upcoming")
                .ThenBy(p => p.StartDate)
                .ToListAsync();

            return View(programmes);
        }

        public async Task<IActionResult> Details(int id)
        {
            var programme = await _context.Programmes
                .Include(p => p.NGO)
                .Include(p => p.ProgrammeInterests)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (programme == null)
            {
                return NotFound();
            }

            bool hasAlreadyRegistered = false;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                if (!string.IsNullOrEmpty(userId))
                {
                    hasAlreadyRegistered = await _context.ProgrammeInterests
                        .AnyAsync(pi => pi.ProgrammeId == id && pi.UserId == userId);
                }
            }

            ViewBag.HasAlreadyRegistered = hasAlreadyRegistered;
            return View(programme);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExpressInterest(int programmeId, string? note)
        {
            var programme = await _context.Programmes
                .Include(p => p.ProgrammeInterests)
                .FirstOrDefaultAsync(p => p.Id == programmeId);

            if (programme == null)
            {
                return NotFound();
            }

            if (programme.Status == "Completed" || programme.Status == "Cancelled")
            {
                TempData["ErrorMessage"] = "Registration is closed for completed or cancelled programmes.";
                return RedirectToAction(nameof(Details), new { id = programmeId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            // Prevent duplicate participation requests
            bool alreadyExists = await _context.ProgrammeInterests
                .AnyAsync(pi => pi.ProgrammeId == programmeId && pi.UserId == user.Id);

            if (alreadyExists)
            {
                TempData["ErrorMessage"] = "You have already registered your interest for this programme.";
                return RedirectToAction(nameof(Details), new { id = programmeId });
            }

            if (programme.MaxParticipants.HasValue && programme.ProgrammeInterests.Count >= programme.MaxParticipants.Value)
            {
                TempData["ErrorMessage"] = "This programme has reached its volunteer capacity.";
                return RedirectToAction(nameof(Details), new { id = programmeId });
            }

            var interest = new ProgrammeInterest
            {
                ProgrammeId = programmeId,
                UserId = user.Id,
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
                Status = "Registered",
                RegisteredAt = DateTime.UtcNow
            };

            _context.ProgrammeInterests.Add(interest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Thank you, {user.FullName}! Your interest in '{programme.Title}' has been recorded.";
            return RedirectToAction(nameof(Details), new { id = programmeId });
        }
    }
}