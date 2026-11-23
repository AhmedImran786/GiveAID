using GiveAID.Data;
using GiveAID.Models;
using GiveAID.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PartnersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _fileUploadService;

        public PartnersController(ApplicationDbContext context, IFileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        public async Task<IActionResult> Index()
        {
            var partners = await _context.Partners.OrderBy(p => p.Name).ToListAsync();
            return View(partners);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Partner { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Partner model, IFormFile? logoFile)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if (logoFile != null && logoFile.Length > 0)
                {
                    model.LogoUrl = await _fileUploadService.UploadImageAsync(logoFile, "partners");
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }

            model.CreatedAt = DateTime.UtcNow;
            _context.Partners.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Partner '{model.Name}' added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var partner = await _context.Partners.FindAsync(id);
            if (partner == null)
            {
                return NotFound();
            }
            return View(partner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Partner model, IFormFile? logoFile)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = await _context.Partners.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            try
            {
                if (logoFile != null && logoFile.Length > 0)
                {
                    var newLogo = await _fileUploadService.UploadImageAsync(logoFile, "partners");
                    _fileUploadService.DeleteFile(existing.LogoUrl);
                    existing.LogoUrl = newLogo;
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }

            existing.Name = model.Name;
            existing.PartnershipType = model.PartnershipType;
            existing.Description = model.Description;
            existing.WebsiteUrl = model.WebsiteUrl;
            existing.IsActive = model.IsActive;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Partner '{existing.Name}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var partner = await _context.Partners.FindAsync(id);
            if (partner == null)
            {
                return NotFound();
            }

            _fileUploadService.DeleteFile(partner.LogoUrl);
            _context.Partners.Remove(partner);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Partner '{partner.Name}' deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}