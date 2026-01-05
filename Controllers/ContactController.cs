using Level_1___Foundation_Building.ViewModels;
using Microsoft.AspNetCore.Mvc;
namespace Level_1___Foundation_Building.Controllers
{
    public class ContactController : Controller
    {
        // GET: /Contact
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Contact
        [HttpPost]
        public IActionResult Index(ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                return Content("Thank you! Your message has been submitted successfully.");
            }

            return View(model);
        }
    }
}
