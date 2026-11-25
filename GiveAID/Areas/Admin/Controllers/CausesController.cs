using GiveAID.Data;
using GiveAID.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CausesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CausesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var raisedTotals = await _context.Donations
                .Where(d => d.PaymentStatus == "Completed")
                .GroupBy(d => d.CauseId)
                .Select(g => new { CauseId = g.Key, Total = g.Sum(x => x.Amount) })
                .ToDictionaryAsync(x => x.CauseId, x => x.Total);

            ViewBag.RaisedTotals = raisedTotals;
            var causes = await _context.Causes.OrderBy(c => c.Id).ToListAsync();
            return View(causes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Cause
            {
                IconClass = "fa-solid fa-hand-holding-heart",
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cause model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.IconClass))
            {
                model.IconClass = "fa-solid fa-hand-holding-heart";
            }

            model.CreatedAt = DateTime.UtcNow;
            _context.Causes.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Cause '{model.Title}' created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cause = await _context.Causes.FindAsync(id);
            if (cause == null)
            {
                return NotFound();
            }
            return View(cause);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cause model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = await _context.Causes.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.IconClass = string.IsNullOrWhiteSpace(model.IconClass) ? "fa-solid fa-hand-holding-heart" : model.IconClass;
            existing.TargetAmount = model.TargetAmount;
            existing.IsActive = model.IsActive;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Cause '{existing.Title}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var cause = await _context.Causes.Include(c => c.Donations).FirstOrDefaultAsync(c => c.Id == id);
            if (cause == null)
            {
                return NotFound();
            }

            if (cause.Donations.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete '{cause.Title}' because it has {cause.Donations.Count} recorded donation(s). Mark it inactive instead.";
                return RedirectToAction(nameof(Index));
            }

            _context.Causes.Remove(cause);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Cause '{cause.Title}' deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}