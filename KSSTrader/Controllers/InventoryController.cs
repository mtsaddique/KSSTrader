using KSSTrader.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace KSSTrader.Controllers
{
    [RoleAuthorize("Admin")]
    public class InventoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
