using Microsoft.AspNetCore.Mvc;

namespace KSSTrader.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
