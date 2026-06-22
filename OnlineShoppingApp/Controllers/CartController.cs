using Microsoft.AspNetCore.Mvc;

namespace OnlineShoppingApp.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add(int id)
        {
            // Add product to cart
            return RedirectToAction("Index");
        }



    }
}
