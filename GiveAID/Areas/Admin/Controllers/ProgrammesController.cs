using GiveAID.Data;
using GiveAID.Models;
using GiveAID.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProgrammesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _fileUploadService;

        public ProgrammesController(ApplicationDbContext context, IFileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        public async Task<IActionResult> Index(string? status)
        {
            var query = _context.Programmes
                .Include(p => p.NGO)
                .Include(p => p.ProgrammeInterests)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                query = query.Where(p => p.Status == status);
            }

            ViewBag.SelectedStatus = status ?? "All";
            var programmes = await query.OrderByDescending(p => p.StartDate).ToListAsync();
            return View(programmes);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateNGOsDropdownAsync();
            return View(new Programme
            {
                StartDate = DateTime.Today.AddDays(7),
                Status = "Upcoming"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Programme model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                await PopulateNGOsDropdownAsync(model.NGOId);
                return View(model);
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    model.ImageUrl = await _fileUploadService.UploadImageAsync(imageFile, "programmes");
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateNGOsDropdownAsync(model.NGOId);
                return View(model);
            }

            model.CreatedAt = DateTime.UtcNow;
            _context.Programmes.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Programme '{model.Title}' created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var programme = await _context.Programmes.FindAsync(id);
            if (programme == null)
            {
                return NotFound();
            }

            await PopulateNGOsDropdownAsync(programme.NGOId);
            return View(programme);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Programme model, IFormFile? imageFile)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await PopulateNGOsDropdownAsync(model.NGOId);
                return View(model);
            }

            var existing = await _context.Programmes.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var newImage = await _fileUploadService.UploadImageAsync(imageFile, "programmes");
                    _fileUploadService.DeleteFile(existing.ImageUrl);
                    existing.ImageUrl = newImage;
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateNGOsDropdownAsync(model.NGOId);
                return View(model);
            }

            existing.NGOId = model.NGOId;
            existing.Title = model.Title;
            existing.ShortDescription = model.ShortDescription;
            existing.Description = model.Description;
            existing.Location = model.Location;
            existing.StartDate = model.StartDate;
            existing.EndDate = model.EndDate;
            existing.MaxParticipants = model.MaxParticipants;
            existing.Status = model.Status;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Programme '{existing.Title}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Participants(int id)
        {
            var programme = await _context.Programmes
                .Include(p => p.NGO)
                .Include(p => p.ProgrammeInterests.OrderByDescending(pi => pi.RegisteredAt))
                    .ThenInclude(pi => pi.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (programme == null)
            {
                return NotFound();
            }

            return View(programme);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateParticipantStatus(int interestId, int programmeId, string status)
        {
            var interest = await _context.ProgrammeInterests.FindAsync(interestId);
            if (interest != null)
            {
                interest.Status = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Participant status updated.";
            }

            return RedirectToAction(nameof(Participants), new { id = programmeId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var programme = await _context.Programmes.FindAsync(id);
            if (programme == null)
            {
                return NotFound();
            }

            _fileUploadService.DeleteFile(programme.ImageUrl);
            _context.Programmes.Remove(programme);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Programme '{programme.Title}' deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateNGOsDropdownAsync(int? selectedNgoId = null)
        {
            var ngos = await _context.NGOs.OrderBy(n => n.Name).ToListAsync();
            ViewBag.NGOList = new SelectList(ngos, "Id", "Name", selectedNgoId);
        }
    }
}