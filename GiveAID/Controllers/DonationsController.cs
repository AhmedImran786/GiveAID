using GiveAID.Data;
using GiveAID.Models;
using GiveAID.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Controllers
{
    [Authorize]
    public class DonationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DonationsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? causeId, int? ngoId, decimal? amount)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var model = new DonationCheckoutViewModel
            {
                CauseId = causeId ?? 0,
                NGOId = ngoId,
                Amount = amount is >= 1 ? amount.Value : 50m,
                DonorName = user.FullName,
                DonorEmail = user.Email ?? string.Empty,
                DonorPhone = user.PhoneNumber,
                CardHolderName = user.FullName
            };

            await PopulateDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(DonationCheckoutViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            string? maskedCard = null;

            if (model.PaymentMethod == "Simulated Card")
            {
                var digitsOnly = new string((model.CardNumber ?? string.Empty).Where(char.IsDigit).ToArray());
                if (digitsOnly.Length < 12 || digitsOnly.Length > 19)
                {
                    ModelState.AddModelError(nameof(model.CardNumber), "Please enter a valid 12 to 19 digit card number.");
                }
                else
                {
                    maskedCard = $"**** {digitsOnly[^4..]}";
                }

                if (string.IsNullOrWhiteSpace(model.CardExpiry))
                {
                    ModelState.AddModelError(nameof(model.CardExpiry), "Expiry date (MM/YY) is required.");
                }

                if (string.IsNullOrWhiteSpace(model.CardCvv) || model.CardCvv.Trim().Length < 3)
                {
                    ModelState.AddModelError(nameof(model.CardCvv), "Valid 3 or 4 digit CVV is required.");
                }
            }

            var cause = await _context.Causes.FirstOrDefaultAsync(c => c.Id == model.CauseId && c.IsActive);
            if (cause == null)
            {
                ModelState.AddModelError(nameof(model.CauseId), "Please select an active cause.");
            }

            if (!ModelState.IsValid || cause == null)
            {
                await PopulateDropdownsAsync(model);
                return View("Index", model);
            }

            var reference = $"GIV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100000, 999999)}";

            var donation = new Donation
            {
                TransactionReference = reference,
                UserId = user.Id,
                CauseId = cause.Id,
                NGOId = model.NGOId,
                Amount = model.Amount,
                DonorName = model.DonorName.Trim(),
                DonorEmail = model.DonorEmail.Trim(),
                DonorPhone = model.DonorPhone?.Trim(),
                Message = model.Message?.Trim(),
                PaymentMethod = model.PaymentMethod,
                MaskedCardNumber = maskedCard,
                PaymentStatus = "Completed",
                DonationDate = DateTime.UtcNow
            };

            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Thank you, {donation.DonorName}! Your donation of ${donation.Amount:N2} has been processed.";
            return RedirectToAction(nameof(Confirmation), new { id = donation.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = _userManager.GetUserId(User);
            var donation = await _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.NGO)
                .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);

            if (donation == null)
            {
                return NotFound();
            }

            return View(donation);
        }

        private async Task PopulateDropdownsAsync(DonationCheckoutViewModel model)
        {
            var activeCauses = await _context.Causes
                .Include(c => c.Donations)
                .Where(c => c.IsActive)
                .OrderBy(c => c.Title)
                .ToListAsync();

            model.Causes = activeCauses.Select(c =>
            {
                var raised = c.Donations
                    .Where(d => d.PaymentStatus == "Completed")
                    .Sum(d => d.Amount);

                return new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.Title} (${raised:N0} / ${c.TargetAmount:N0} raised)",
                    Selected = c.Id == model.CauseId
                };
            }).ToList();

            if (model.CauseId == 0 && activeCauses.Count > 0)
            {
                model.CauseId = activeCauses[0].Id;
            }

            var verifiedNgos = await _context.NGOs
                .Where(n => n.IsActive)
                .OrderBy(n => n.Name)
                .ToListAsync();

            model.NGOs = verifiedNgos.Select(n => new SelectListItem
            {
                Value = n.Id.ToString(),
                Text = string.IsNullOrWhiteSpace(n.Address) ? n.Name : $"{n.Name} — {n.Address}",
                Selected = n.Id == model.NGOId
            }).ToList();
        }
    }
}