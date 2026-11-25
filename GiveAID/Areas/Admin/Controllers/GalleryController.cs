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
    public class GalleryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _fileUploadService;

        public GalleryController(ApplicationDbContext context, IFileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.Gallery.OrderByDescending(g => g.UploadedAt).ToListAsync();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new GalleryItem { Category = "Events", IsFeatured = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GalleryItem model, IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Please select an image file to upload.");
                return View(model);
            }

            try
            {
                model.ImageUrl = await _fileUploadService.UploadImageAsync(imageFile, "gallery") ?? string.Empty;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }

            ModelState.Remove(nameof(GalleryItem.ImageUrl));
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.UploadedAt = DateTime.UtcNow;
            _context.Gallery.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Photo uploaded to Gallery successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var item = await _context.Gallery.FindAsync(id);
            if (item != null)
            {
                item.IsFeatured = !item.IsFeatured;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Gallery item featured status updated.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Gallery.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            _fileUploadService.DeleteFile(item.ImageUrl);
            _context.Gallery.Remove(item);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Photo deleted from Gallery.";
            return RedirectToAction(nameof(Index));
        }
    }
}