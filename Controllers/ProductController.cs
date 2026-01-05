using Microsoft.AspNetCore.Mvc;
using Level_1___Foundation_Building.Models;

namespace Level_1___Foundation_Building.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            // ViewData
            ViewData["Title"] = "Product Page";

            // ViewBag
            ViewBag.FooterText = "© 2026 Product Store";

            // Model
            var product = new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 75000,
                Category = "Electronics"
            };

            return View(product);
        }
    }
}
