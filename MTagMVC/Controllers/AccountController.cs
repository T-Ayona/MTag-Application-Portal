using Microsoft.AspNetCore.Mvc;
using MTagMVC.Data;
using MTagMVC.Models.DTOs;
using System.Linq;

namespace MTagMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        public AccountController(AppDbContext db) { _db = db; }

        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(LoginDto dto, string loginType)
        {
            if (loginType == "admin")
            {
                var admin = _db.Admins.FirstOrDefault(a => a.AdminEmail == dto.Email && a.AdminPassword == dto.Password);
                if (admin != null)
                {
                    HttpContext.Session.SetInt32("userid", admin.AdminID);
                    HttpContext.Session.SetString("username", admin.AdminName ?? "Admin");
                    HttpContext.Session.SetString("role", "Admin");
                    TempData["Success"] = "Admin Access Granted. Welcome, " + admin.AdminName + ".";
                    return RedirectToAction("Dashboard", "Admin");
                }
                TempData["Error"] = "Invalid Admin Credentials. Please contact support if you forgot your password.";
                return View(dto);
            }

            var user = _db.Users.FirstOrDefault(u => u.Email == dto.Email && u.Password == dto.Password && u.Role == "User");
            if (user != null)
            {
                HttpContext.Session.SetInt32("userid", user.UserID);
                HttpContext.Session.SetString("username", user.FullName ?? "");
                HttpContext.Session.SetString("role", "User");
                TempData["Success"] = "Welcome Back! Loading your dashboard...";
                return RedirectToAction("Dashboard", "User");
            }

            TempData["Error"] = "Invalid User Credentials. Please check your email and password.";
            return View(dto);
        }

        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegisterDto dto)
        {
            bool emailExists = _db.Users.Any(u => u.Email == dto.Email);
            if (emailExists)
            {
                TempData["Error"] = "Error: Registration failed. Email might already exist.";
                return View(dto);
            }

            bool cnicExists = _db.Users.Any(u => u.CNIC == dto.CNIC);
            if (cnicExists)
            {
                TempData["Error"] = "Error: Registration failed. CNIC might already exist.";
                return View(dto);
            }

            var newUser = new Models.User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = dto.Password,
                CNIC = dto.CNIC,
                Role = "User",
                RegDate = DateTime.Now,
                ApplicationStatus = "Not Applied",
                CurrentBalance = 0
            };
            _db.Users.Add(newUser);
            _db.SaveChanges();
            TempData["Success"] = "Registration Successful!";
            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}