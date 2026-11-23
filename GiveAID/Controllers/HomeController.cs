using GiveAID.Data;
using GiveAID.Models;
using GiveAID.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GiveAID.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var causeTotals = await _context.Donations
                .Where(d => d.PaymentStatus == "Completed")
                .GroupBy(d => d.CauseId)
                .Select(g => new { CauseId = g.Key, Total = g.Sum(x => x.Amount) })
                .ToDictionaryAsync(x => x.CauseId, x => x.Total);

            var viewModel = new HomeViewModel
            {
                ReadAboutUs = await _context.AboutSections.FirstOrDefaultAsync(a => a.SectionKey == "ReadAboutUs"),
                OurMission = await _context.AboutSections.FirstOrDefaultAsync(a => a.SectionKey == "OurMission"),
                FeaturedNGOs = await _context.NGOs
                    .Where(n => n.IsActive)
                    .OrderByDescending(n => n.CreatedAt)
                    .Take(4)
                    .ToListAsync(),
                FeaturedCauses = await _context.Causes
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Id)
                    .Take(6)
                    .ToListAsync(),
                UpcomingProgrammes = await _context.Programmes
                    .Include(p => p.NGO)
                    .Where(p => p.Status == "Upcoming")
                    .OrderBy(p => p.StartDate)
                    .Take(3)
                    .ToListAsync(),
                Partners = await _context.Partners
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.Id)
                    .ToListAsync(),
                GalleryPreview = await _context.Gallery
                    .Where(g => g.IsFeatured)
                    .OrderByDescending(g => g.UploadedAt)
                    .Take(4)
                    .ToListAsync(),
                TotalNGOs = await _context.NGOs.CountAsync(n => n.IsActive),
                TotalProgrammes = await _context.Programmes.CountAsync(),
                TotalDonors = await _context.Users.CountAsync(),
                TotalFundsRaised = await _context.Donations
                    .Where(d => d.PaymentStatus == "Completed")
                    .SumAsync(d => (decimal?)d.Amount) ?? 0m,
                CauseRaisedAmounts = causeTotals
            };

            return View(viewModel);
        }

        public async Task<IActionResult> About()
        {
            var viewModel = new AboutUsViewModel
            {
                Sections = await _context.AboutSections
                    .OrderBy(s => s.DisplayOrder)
                    .ToListAsync(),
                TotalNGOs = await _context.NGOs.CountAsync(n => n.IsActive),
                TotalCauses = await _context.Causes.CountAsync(c => c.IsActive),
                TotalProgrammes = await _context.Programmes.CountAsync(),
                TotalFundsRaised = await _context.Donations
                    .Where(d => d.PaymentStatus == "Completed")
                    .SumAsync(d => (decimal?)d.Amount) ?? 0m
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Partners()
        {
            var partners = await _context.Partners
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(partners);
        }

        public async Task<IActionResult> Gallery(string? category)
        {
            var query = _context.Gallery.AsQueryable();

            var categories = await _context.Gallery
                .Select(g => g.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(g => g.Category == category);
            }

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = category;

            var items = await query
                .OrderByDescending(g => g.UploadedAt)
                .ToListAsync();

            return View(items);
        }

        public async Task<IActionResult> HelpCentre(string? search, string? category)
        {
            var query = _context.HelpCentre.Where(h => h.IsPublished);

            var categories = await _context.HelpCentre
                .Where(h => h.IsPublished)
                .Select(h => h.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(h => h.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(h => h.Question.Contains(term) || h.Answer.Contains(term));
            }

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = category;
            ViewBag.SearchTerm = search;

            var faqs = await query
                .OrderBy(h => h.DisplayOrder)
                .ThenBy(h => h.Id)
                .ToListAsync();

            return View(faqs);
        }

        [HttpGet]
        public async Task<IActionResult> Contact()
        {
            var model = new ContactFormViewModel();
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    model.SenderName = user.FullName;
                    model.SenderEmail = user.Email ?? string.Empty;
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                userId = currentUser?.Id;
            }

            var newQuery = new Query
            {
                UserId = userId,
                SenderName = model.SenderName.Trim(),
                SenderEmail = model.SenderEmail.Trim(),
                Subject = model.Subject.Trim(),
                Message = model.Message.Trim(),
                Status = "Open",
                CreatedAt = DateTime.UtcNow
            };

            _context.Queries.Add(newQuery);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Thank you for contacting Give-AID! Your enquiry has been recorded and our team will reply shortly.";
            return RedirectToAction(nameof(Contact));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}