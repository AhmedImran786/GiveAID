using GiveAID.Data;
using GiveAID.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HelpCentreController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HelpCentreController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.HelpCentre
                .OrderBy(h => h.DisplayOrder)
                .ThenBy(h => h.Id)
                .ToListAsync();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new HelpCentreItem { Category = "Donations", DisplayOrder = 1, IsPublished = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HelpCentreItem model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.HelpCentre.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Help Centre FAQ added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.HelpCentre.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HelpCentreItem model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = await _context.HelpCentre.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Category = model.Category;
            existing.Question = model.Question;
            existing.Answer = model.Answer;
            existing.DisplayOrder = model.DisplayOrder;
            existing.IsPublished = model.IsPublished;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Help Centre FAQ updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.HelpCentre.FindAsync(id);
            if (item != null)
            {
                _context.HelpCentre.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "FAQ deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}