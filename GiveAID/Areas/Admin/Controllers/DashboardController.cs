using GiveAID.Data;
using GiveAID.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new AdminDashboardViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalNGOs = await _context.NGOs.CountAsync(),
                TotalDonations = await _context.Donations.CountAsync(d => d.PaymentStatus == "Completed"),
                TotalDonationAmount = await _context.Donations
                    .Where(d => d.PaymentStatus == "Completed")
                    .SumAsync(d => (decimal?)d.Amount) ?? 0m,
                TotalProgrammes = await _context.Programmes.CountAsync(),
                UpcomingProgrammesCount = await _context.Programmes.CountAsync(p => p.Status == "Upcoming"),
                OpenQueriesCount = await _context.Queries.CountAsync(q => q.Status == "Open" || q.Status == "In Progress"),
                RecentDonations = await _context.Donations
                    .Include(d => d.Cause)
                    .Include(d => d.User)
                    .OrderByDescending(d => d.DonationDate)
                    .Take(5)
                    .ToListAsync(),
                RecentUsers = await _context.Users
                    .OrderByDescending(u => u.CreatedAt)
                    .Take(5)
                    .ToListAsync(),
                RecentQueries = await _context.Queries
                    .OrderByDescending(q => q.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }
}