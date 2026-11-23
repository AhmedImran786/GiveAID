using GiveAID.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Controllers
{
    public class NGOsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NGOsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? sort)
        {
            var query = _context.NGOs
                .Include(n => n.Programmes)
                .Where(n => n.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(n =>
                    n.Name.Contains(term) ||
                    n.ShortDescription.Contains(term) ||
                    (n.Address != null && n.Address.Contains(term)));
            }

            query = sort switch
            {
                "name_desc" => query.OrderByDescending(n => n.Name),
                "newest" => query.OrderByDescending(n => n.CreatedAt),
                _ => query.OrderBy(n => n.Name)
            };

            ViewBag.SearchTerm = search;
            ViewBag.SortOrder = sort;

            var ngos = await query.ToListAsync();
            return View(ngos);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ngo = await _context.NGOs
                .Include(n => n.Programmes.OrderByDescending(p => p.StartDate))
                .FirstOrDefaultAsync(n => n.Id == id && n.IsActive);

            if (ngo == null)
            {
                return NotFound();
            }

            return View(ngo);
        }
    }
}