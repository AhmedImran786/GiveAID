using GiveAID.Data;
using GiveAID.Models;
using GiveAID.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var completedDonations = _context.Donations
                .Where(d => d.UserId == user.Id && d.PaymentStatus == "Completed");

            var viewModel = new UserDashboardViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                MemberSince = user.CreatedAt,
                TotalDonated = await completedDonations.SumAsync(d => (decimal?)d.Amount) ?? 0m,
                CompletedDonationsCount = await completedDonations.CountAsync(),
                RegisteredProgrammesCount = await _context.ProgrammeInterests.CountAsync(pi => pi.UserId == user.Id),
                OpenQueriesCount = await _context.Queries.CountAsync(q => q.UserId == user.Id && q.Status != "Closed"),
                InvitationsSentCount = await _context.Invitations.CountAsync(i => i.SenderUserId == user.Id),
                RecentDonations = await _context.Donations
                    .Include(d => d.Cause)
                    .Include(d => d.NGO)
                    .Where(d => d.UserId == user.Id)
                    .OrderByDescending(d => d.DonationDate)
                    .Take(5)
                    .ToListAsync(),
                UpcomingProgrammes = await _context.ProgrammeInterests
                    .Include(pi => pi.Programme)
                        .ThenInclude(p => p!.NGO)
                    .Where(pi => pi.UserId == user.Id)
                    .OrderByDescending(pi => pi.RegisteredAt)
                    .Take(4)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }
}