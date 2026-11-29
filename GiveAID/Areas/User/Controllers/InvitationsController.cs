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
    public class InvitationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InvitationsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            ViewBag.SentInvitations = await _context.Invitations
                .Where(i => i.SenderUserId == userId)
                .OrderByDescending(i => i.SentAt)
                .ToListAsync();

            return View(new Invitation
            {
                Message = "Hi! I've been supporting verified welfare causes and community programmes on Give-AID. Join me in making a positive impact!"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(Invitation model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            ModelState.Remove(nameof(Invitation.SenderUserId));
            ModelState.Remove(nameof(Invitation.DeliveryStatus));

            if (!ModelState.IsValid)
            {
                ViewBag.SentInvitations = await _context.Invitations
                    .Where(i => i.SenderUserId == user.Id)
                    .OrderByDescending(i => i.SentAt)
                    .ToListAsync();
                return View("Index", model);
            }

            var invitation = new Invitation
            {
                SenderUserId = user.Id,
                FriendName = model.FriendName.Trim(),
                FriendEmail = model.FriendEmail.Trim(),
                Message = model.Message.Trim(),
                DeliveryStatus = "Recorded (Demo Mode)",
                SentAt = DateTime.UtcNow
            };

            _context.Invitations.Add(invitation);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Invitation recorded and sent to {invitation.FriendName} ({invitation.FriendEmail})!";
            return RedirectToAction(nameof(Index));
        }
    }
}