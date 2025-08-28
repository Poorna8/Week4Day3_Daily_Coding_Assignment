using Microsoft.AspNetCore.Mvc;
using Registration_and_Validation_System.Models;

namespace Registration_and_Validation_System.Controllers
{
    public class RegistrationController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(UserRegistration model)
        {
            if (ModelState.IsValid)
            {
                // Simulate saving user data (in real apps use DB)
                TempData["Success"] = $"User {model.Username} registered successfully!";
                return RedirectToAction("Success");
            }
            return View(model);
        }

        public IActionResult Success()
        {
            ViewBag.Message = TempData["Success"];
            return View();
        }
    }
}

