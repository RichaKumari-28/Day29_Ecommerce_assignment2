using Microsoft.AspNetCore.Mvc;

namespace Day29_Ecommerce_assignment2.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
