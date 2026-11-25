using Microsoft.AspNetCore.Mvc;

namespace GiveAID.Areas.User.Controllers
{
    public class ProgrammesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
