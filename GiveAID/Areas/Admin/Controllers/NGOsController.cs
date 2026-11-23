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
    public class NGOsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _fileUploadService;

        public NGOsController(ApplicationDbContext context, IFileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.NGOs.Include(n => n.Programmes).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(n => n.Name.Contains(term) || n.Email.Contains(term) || (n.Address != null && n.Address.Contains(term)));
            }

            ViewBag.SearchTerm = search;
            return View(await query.OrderByDescending(n => n.CreatedAt).ToListAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new NGO { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NGO model, IFormFile? logoFile)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if (logoFile != null && logoFile.Length > 0)
                {
                    model.LogoUrl = await _fileUploadService.UploadImageAsync(logoFile, "ngos");
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }

            model.CreatedAt = DateTime.UtcNow;
            _context.NGOs.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"NGO '{model.Name}' has been added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ngo = await _context.NGOs.FindAsync(id);
            if (ngo == null)
            {
                return NotFound();
            }
            return View(ngo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NGO model, IFormFile? logoFile)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = await _context.NGOs.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            try
            {
                if (logoFile != null && logoFile.Length > 0)
                {
                    var newLogoUrl = await _fileUploadService.UploadImageAsync(logoFile, "ngos");
                    _fileUploadService.DeleteFile(existing.LogoUrl);
                    existing.LogoUrl = newLogoUrl;
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }

            existing.Name = model.Name;
            existing.ShortDescription = model.ShortDescription;
            existing.Description = model.Description;
            existing.Email = model.Email;
            existing.Phone = model.Phone;
            existing.Address = model.Address;
            existing.WebsiteUrl = model.WebsiteUrl;
            existing.RegistrationNumber = model.RegistrationNumber;
            existing.IsActive = model.IsActive;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"NGO '{existing.Name}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ngo = await _context.NGOs.Include(n => n.Programmes).FirstOrDefaultAsync(n => n.Id == id);
            if (ngo == null)
            {
                return NotFound();
            }

            if (ngo.Programmes.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete '{ngo.Name}' because it has {ngo.Programmes.Count} associated programme(s). Delete or reassign those programmes first.";
                return RedirectToAction(nameof(Index));
            }

            _fileUploadService.DeleteFile(ngo.LogoUrl);
            _context.NGOs.Remove(ngo);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"NGO '{ngo.Name}' has been deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}