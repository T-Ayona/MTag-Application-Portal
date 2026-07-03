using Microsoft.AspNetCore.Mvc;
using MTagMVC.Data;
using System.Linq;

namespace MTagMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var news = _db.News.OrderByDescending(n => n.DatePosted).Take(5).ToList();
            return View("~/Views/Home/Index.cshtml", news);
        }

        public IActionResult About() => View("~/Views/Info/About.cshtml");

        public IActionResult AboutUs() => View("~/Views/Info/AboutUs.cshtml");

        public IActionResult Help() => View("~/Views/Info/Help.cshtml");

        public IActionResult ContactUs() => View("~/Views/Info/ContactUs.cshtml");

        [HttpPost]
        public IActionResult ContactUs(string name, string email, string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                _db.Complaints.Add(new Models.Complaint
                {
                    UserID = HttpContext.Session.GetInt32("userid"),
                    Subject = "General Inquiry from " + (string.IsNullOrEmpty(name) ? "Guest" : name),
                    Message = message + (string.IsNullOrEmpty(email) ? "" : " [From: " + email + "]"),
                    Status = "Open",
                    CreatedAt = DateTime.Now
                });
                _db.SaveChanges();
            }
            TempData["Success"] = "Your message has been sent successfully!";
            return RedirectToAction("ContactUs");
        }

        // ── NEW: M-Tag Centers Map Page ──
        // No database needed — centers are hardcoded since they are fixed locations.
        public IActionResult MTagCenters()
        {
            return View("~/Views/Home/MTagCenters.cshtml");
        }
    }
}
