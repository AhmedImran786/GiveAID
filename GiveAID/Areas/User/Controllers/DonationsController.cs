using GiveAID.Data;
using GiveAID.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.User.Controllers
{
    [Area("User")]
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

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var donations = await _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.NGO)
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            ViewBag.TotalContributed = donations
                .Where(d => d.PaymentStatus == "Completed")
                .Sum(d => d.Amount);

            return View(donations);
        }

        public async Task<IActionResult> Receipt(int id)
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
    }
}