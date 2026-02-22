using Microsoft.AspNetCore.Mvc;
using KSSTrader.Attributes;


namespace KSSTrader.Controllers
{
    [RoleAuthorize("Admin")]
    public class UserRegController : Controller
    {
        public IActionResult UserReg()
        {
            return View();
        }
    }
}
