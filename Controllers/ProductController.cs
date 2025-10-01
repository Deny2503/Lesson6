using Lesson6.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lesson6.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Product product)
        {
            if (ModelState.IsValid)
            {
                return View("Created", product);
            }

            return View(product);
        }
    }
}
