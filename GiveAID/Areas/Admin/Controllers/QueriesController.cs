using GiveAID.Data;
using GiveAID.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QueriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public QueriesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? status)
        {
            var query = _context.Queries
                .Include(q => q.Replies)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                query = query.Where(q => q.Status == status);
            }

            ViewBag.SelectedStatus = status ?? "All";
            return View(await query.OrderByDescending(q => q.CreatedAt).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _context.Queries
                .Include(q => q.User)
                .Include(q => q.Replies.OrderBy(r => r.RepliedAt))
                    .ThenInclude(r => r.RepliedByUser)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int queryId, string replyMessage, string status)
        {
            var ticket = await _context.Queries.FindAsync(queryId);
            if (ticket == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(replyMessage))
            {
                TempData["ErrorMessage"] = "Reply message cannot be empty.";
                return RedirectToAction(nameof(Details), new { id = queryId });
            }

            var adminUser = await _userManager.GetUserAsync(User);
            if (adminUser == null)
            {
                return Challenge();
            }

            var reply = new QueryReply
            {
                QueryId = queryId,
                RepliedByUserId = adminUser.Id,
                SenderDisplayName = adminUser.FullName,
                IsAdminReply = true,
                ReplyMessage = replyMessage.Trim(),
                RepliedAt = DateTime.UtcNow
            };

            _context.QueryReplies.Add(reply);
            ticket.Status = string.IsNullOrWhiteSpace(status) ? "Answered" : status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reply sent and query status updated.";
            return RedirectToAction(nameof(Details), new { id = queryId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int queryId, string status)
        {
            var ticket = await _context.Queries.FindAsync(queryId);
            if (ticket != null)
            {
                ticket.Status = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Query status updated to '{status}'.";
            }
            return RedirectToAction(nameof(Details), new { id = queryId });
        }
    }
}