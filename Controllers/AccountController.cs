using Microsoft.AspNetCore.Mvc;

namespace StudShop.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(string email, string password, bool rememberMe = false)
        {
            // TODO: Implement login logic
            return RedirectToAction("Index", "Shop");
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(string firstName, string lastName, string email, string phone, string password, string confirmPassword, bool agreeTerms = false)
        {
            // TODO: Implement registration logic
            return RedirectToAction("Index", "Shop");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            // TODO: Implement logout logic
            return RedirectToAction("Index", "Shop");
        }
    }
}
