using GiveAID.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DonationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? status, int? causeId)
        {
            var query = _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.NGO)
                .Include(d => d.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(d =>
                    d.TransactionReference.Contains(term) ||
                    d.DonorName.Contains(term) ||
                    d.DonorEmail.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                query = query.Where(d => d.PaymentStatus == status);
            }

            if (causeId.HasValue)
            {
                query = query.Where(d => d.CauseId == causeId.Value);
            }

            var donations = await query.OrderByDescending(d => d.DonationDate).ToListAsync();

            ViewBag.SearchTerm = search;
            ViewBag.SelectedStatus = status ?? "All";
            ViewBag.SelectedCauseId = causeId;
            ViewBag.Causes = await _context.Causes.OrderBy(c => c.Title).ToListAsync();
            ViewBag.FilteredCompletedSum = donations
                .Where(d => d.PaymentStatus == "Completed")
                .Sum(d => d.Amount);

            return View(donations);
        }

        public async Task<IActionResult> Details(int id)
        {
            var donation = await _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.NGO)
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donation == null)
            {
                return NotFound();
            }

            return View(donation);
        }
    }
}