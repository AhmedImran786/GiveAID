using Microsoft.AspNetCore.Mvc;

namespace GiveAID.Areas.User.Controllers
{
    public class DonationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
