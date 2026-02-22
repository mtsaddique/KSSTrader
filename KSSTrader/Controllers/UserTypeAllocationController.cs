using Microsoft.AspNetCore.Mvc;
using KSSTrader.Attributes;

namespace KSSTrader.Controllers
{
    [RoleAuthorize("Admin")]
    public class UserTypeAllocationController : Controller
    {
        public IActionResult UserTypeAllocationForm()
        {
            return View();
        }
        public IActionResult UserTypeAllocationTable()
        {
            return View();
        }
    }
}
