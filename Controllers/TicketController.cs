using Lesson6.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lesson6.Controllers
{
    public class TicketController : Controller
    {
        public IActionResult Order()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Order(TicketOrder order)
        {
            if (ModelState.IsValid)
            {
                return View("Confirmation", order);
            }

            return View(order);
        }
    }
}
