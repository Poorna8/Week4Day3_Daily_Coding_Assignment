using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using FeedbackProtal.Models;

namespace FeedbackProtal.Controllers
{
    public class FeedbackController : Controller
    {
        private static List<Feedback> _feedbacks = new();

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                _feedbacks.Add(feedback);
                return RedirectToAction("List");
            }
            return View(feedback);
        }

        public IActionResult List()
        {
            return View(_feedbacks);
        }
    }
}
