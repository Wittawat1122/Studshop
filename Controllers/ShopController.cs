using Microsoft.AspNetCore.Mvc;

namespace StudShop.Controllers
{
    public class ShopController : Controller
    {
        // GET: /Shop/Index or /Shop/
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Shop/Products
        public IActionResult Products()
        {
            return View();
        }

        // GET: /Shop/Product/{id}
        public IActionResult ProductDetail(int id)
        {
            return View();
        }

        // GET: /Shop/Cart
        public IActionResult Cart()
        {
            return View();
        }

        // GET: /Shop/Checkout
        public IActionResult Checkout()
        {
            return View();
        }

        // GET: /Shop/Promotions
        public IActionResult Promotions()
        {
            return View();
        }
    }
}
