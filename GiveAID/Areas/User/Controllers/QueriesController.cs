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
    public class QueriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public QueriesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: User/Queries
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var queries = await _context.Queries
                .Include(q => q.Replies)
                .Where(q => q.UserId == userId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return View(queries);
        }

        // GET: User/Queries/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: User/Queries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string subject, string message)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(message))
            {
                TempData["ErrorMessage"] = "Both subject and message are required.";
                return View();
            }

            var query = new Query
            {
                UserId = user.Id,
                SenderName = user.FullName,
                SenderEmail = user.Email ?? string.Empty,
                Subject = subject.Trim(),
                Message = message.Trim(),
                Status = "Open",
                CreatedAt = DateTime.UtcNow
            };

            _context.Queries.Add(query);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your query has been submitted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: User/Queries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);

            var query = await _context.Queries
                .Include(q => q.Replies.OrderBy(r => r.RepliedAt))
                .FirstOrDefaultAsync(q => q.Id == id && q.UserId == userId);

            if (query == null)
            {
                return NotFound();
            }

            return View(query);
        }

        // POST: User/Queries/FollowUp
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FollowUp(int queryId, string replyMessage)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var query = await _context.Queries
                .FirstOrDefaultAsync(q => q.Id == queryId && q.UserId == user.Id);

            if (query == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(replyMessage))
            {
                TempData["ErrorMessage"] = "Reply message cannot be empty.";
                return RedirectToAction(nameof(Details), new { id = queryId });
            }

            var reply = new QueryReply
            {
                QueryId = query.Id,
                RepliedByUserId = user.Id,
                SenderDisplayName = user.FullName,
                IsAdminReply = false,
                ReplyMessage = replyMessage.Trim(),
                RepliedAt = DateTime.UtcNow
            };

            _context.QueryReplies.Add(reply);
            query.Status = "Open";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your follow-up message has been posted.";
            return RedirectToAction(nameof(Details), new { id = queryId });
        }
    }
}