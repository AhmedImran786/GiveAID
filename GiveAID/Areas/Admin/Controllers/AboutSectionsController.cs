using GiveAID.Data;
using GiveAID.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AboutSectionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutSectionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sections = await _context.AboutSections.OrderBy(s => s.DisplayOrder).ToListAsync();
            return View(sections);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var section = await _context.AboutSections.FindAsync(id);
            if (section == null)
            {
                return NotFound();
            }
            return View(section);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AboutSection model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = await _context.AboutSections.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Title = model.Title;
            existing.Subtitle = model.Subtitle;
            existing.Content = model.Content;
            existing.DisplayOrder = model.DisplayOrder;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"About Us section '{existing.Title}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}