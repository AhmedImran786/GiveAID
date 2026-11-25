using Microsoft.AspNetCore.Mvc;

namespace GiveAID.Areas.User.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
