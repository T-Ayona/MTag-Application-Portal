using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MTagMVC.Data;
using MTagMVC.Models;
using MTagMVC.Services;   // ← ADD THIS
using System.Linq;

namespace MTagMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private readonly EmailService _emailService;   // ← ADD THIS

        // ── Constructor — inject EmailService ────────────────────────────────
        public AdminController(AppDbContext db, EmailService emailService)
        {
            _db = db;
            _emailService = emailService;   // ← ADD THIS
        }

        private IActionResult RequireAdmin()
        {
            if (HttpContext.Session.GetString("role") != "Admin")
                return RedirectToAction("Login", "Account");
            return null!;
        }

        public IActionResult Dashboard()
        {
            var check = RequireAdmin();
            if (check != null) return check;

            ViewBag.Pending = _db.Users.Count(u => u.ApplicationStatus == "Pending");
            ViewBag.Approved = _db.Users.Count(u => u.ApplicationStatus == "Approved");
            ViewBag.Users = _db.Users.Count(u => u.Role == "User");

            // Real revenue from WalletTransactions (Recharge type)
            decimal totalRevenue = _db.WalletTransactions
                .Where(w => w.TransactionType == "Recharge")
                .Sum(w => (decimal?)w.Amount) ?? 0;
            if (totalRevenue == 0)
            {
                totalRevenue = _db.Applications.Count(a => a.Status == "Approved") * 250;
            }
            ViewBag.Revenue = totalRevenue.ToString("N0");

            var complaints = _db.Complaints
                .Include(c => c.User)
                .Where(c => c.Status != "Resolved" && c.Status != "Dismissed")
                .OrderByDescending(c => c.CreatedAt)
                .Take(10)
                .ToList();
            return View(complaints);
        }

        [HttpPost]
        public IActionResult ResolveComplaint(int complaintId)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var complaint = _db.Complaints.Find(complaintId);
            if (complaint != null)
            {
                complaint.Status = "Resolved";
                _db.Notifications.Add(new Notification
                {
                    UserID = complaint.UserID,
                    Message = $"Your inquiry/complaint regarding '{complaint.Subject}' has been marked as Resolved.",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                });
                _db.SaveChanges();
            }
            TempData["Success"] = "Complaint marked as Resolved!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult DismissComplaint(int complaintId)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var complaint = _db.Complaints.Find(complaintId);
            if (complaint != null)
            {
                complaint.Status = "Dismissed";
                _db.SaveChanges();
            }
            TempData["Success"] = "Complaint dismissed from Dashboard.";
            return RedirectToAction("Dashboard");
        }

        public IActionResult ManageApplications(string? search, string? statusFilter)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var apps = _db.Applications
                .Include(a => a.User)
                .Include(a => a.Vehicle)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                apps = apps.Where(a => a.Vehicle!.VehicleNumber!.Contains(search) || a.User!.FullName!.Contains(search));

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
                apps = apps.Where(a => a.Status == statusFilter);

            ViewBag.PendingCount = _db.Applications.Count(a => a.Status == "Pending");
            ViewBag.ApprovedCount = _db.Applications.Count(a => a.Status == "Approved");
            ViewBag.RejectedCount = _db.Applications.Count(a => a.Status == "Rejected");
            ViewBag.Search = search;
            ViewBag.StatusFilter = statusFilter;

            return View(apps.OrderByDescending(a => a.AppDate).ToList());
        }

        // ── UpdateApplicationStatus — sends Approved OR Rejected email ────────
        [HttpPost]
        public async Task<IActionResult> UpdateApplicationStatus(int appId, string status, string? rejectReason)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var app = _db.Applications.Include(a => a.User).FirstOrDefault(a => a.ApplicationID == appId);
            if (app != null)
            {
                app.Status = status;
                string mtagId = "";

                if (status == "Approved")
                {
                    mtagId = "MT-" + new Random().Next(100000, 999999).ToString();
                    app.MTagID = mtagId;
                }

                if (app.User != null)
                {
                    app.User.ApplicationStatus = status;
                    app.User.RejectionReason = rejectReason;
                    if (status == "Approved")
                    {
                        app.User.MTagNumber = mtagId;
                        app.User.CurrentBalance = 500;
                    }

                    string notifyMsg = status == "Approved"
                        ? $"Congratulations! Your M-Tag application has been approved. Your M-Tag ID is {mtagId}."
                        : $"Your M-Tag application has been {status}. {(string.IsNullOrEmpty(rejectReason) ? "" : "Reason: " + rejectReason)}";

                    _db.Notifications.Add(new Notification
                    {
                        UserID = app.UserID,
                        Message = notifyMsg,
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });
                }

                _db.SaveChanges();

                // ── SEND EMAIL based on new status ────────────────────────────
                if (app.User != null && !string.IsNullOrWhiteSpace(app.User.Email))
                {
                    string userEmail = app.User.Email;
                    string userFullName = app.User.FullName ?? "Applicant";

                    // Fire-and-forget — don't block admin UI if email fails
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            if (status == "Approved")
                            {
                                await _emailService.SendApplicationApprovedEmail(
                                    userEmail, userFullName, mtagId);
                            }
                            else if (status == "Rejected")
                            {
                                await _emailService.SendApplicationRejectedEmail(
                                    userEmail, userFullName, rejectReason);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Email Error] Status email failed: {ex.Message}");
                        }
                    });
                }
                // ─────────────────────────────────────────────────────────────

                TempData["Success"] = $"Application status updated to {status}. Email notification sent.";
            }
            return RedirectToAction("ManageApplications");
        }

        public IActionResult ManageUsers(string? search)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var users = _db.Users
                .Where(u => u.Role == "User")
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                users = users.Where(u => u.FullName!.Contains(search) || u.Email!.Contains(search) || u.MTagNumber!.Contains(search));

            ViewBag.Search = search;
            return View(users.OrderBy(u => u.FullName).ToList());
        }

        [HttpPost]
        public IActionResult DeleteUser(int userId)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var user = _db.Users.Find(userId);
            if (user != null)
            {
                _db.Users.Remove(user);
                _db.SaveChanges();
                TempData["Success"] = "User deleted successfully.";
            }
            return RedirectToAction("ManageUsers");
        }

        public IActionResult AllComplaints(string? statusFilter)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var complaints = _db.Complaints
                .Include(c => c.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
                complaints = complaints.Where(c => c.Status == statusFilter);

            ViewBag.StatusFilter = statusFilter;
            return View(complaints.OrderByDescending(c => c.CreatedAt).ToList());
        }

        public IActionResult AddNews()
        {
            var check = RequireAdmin();
            if (check != null) return check;
            var news = _db.News.OrderByDescending(n => n.DatePosted).ToList();
            return View(news);
        }

        [HttpPost]
        public IActionResult AddNews(string title, string content)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Please fill all fields.";
                return RedirectToAction("AddNews");
            }
            _db.News.Add(new News { NewsTitle = title, NewsContent = content, DatePosted = DateTime.Now });
            _db.SaveChanges();
            TempData["Success"] = "News posted successfully!";
            return RedirectToAction("AddNews");
        }

        [HttpPost]
        public IActionResult DeleteNews(int newsId)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var news = _db.News.Find(newsId);
            if (news != null) { _db.News.Remove(news); _db.SaveChanges(); }
            return RedirectToAction("AddNews");
        }

        public IActionResult Analytics()
        {
            var check = RequireAdmin();
            if (check != null) return check;

            // Real revenue from WalletTransactions (Recharge type)
            decimal revenue = _db.WalletTransactions
                .Where(w => w.TransactionType == "Recharge")
                .Sum(w => (decimal?)w.Amount) ?? 0;
            if (revenue == 0)
            {
                revenue = _db.Applications.Count(a => a.Status == "Approved") * 250;
            }
            ViewBag.TotalRevenue = "PKR " + revenue.ToString("N0");

            ViewBag.TotalVehicles = _db.Applications.Count(a => a.Status == "Approved");
            ViewBag.TotalUsers = _db.Users.Count(u => u.Role == "User");
            ViewBag.PendingApps = _db.Applications.Count(a => a.Status == "Pending");

            var appStatuses = _db.Applications
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            ViewBag.ApprovedCount = appStatuses.FirstOrDefault(s => s.Status == "Approved")?.Count ?? 0;
            ViewBag.PendingCount = appStatuses.FirstOrDefault(s => s.Status == "Pending")?.Count ?? 0;
            ViewBag.RejectedCount = appStatuses.FirstOrDefault(s => s.Status == "Rejected")?.Count ?? 0;

            var vehicleTypes = _db.Vehicles
                .GroupBy(v => v.VehicleType)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToList();

            ViewBag.VehLabels = string.Join(",", vehicleTypes.Select(v => $"'{v.Type}'"));
            ViewBag.VehData = string.Join(",", vehicleTypes.Select(v => v.Count));

            return View();
        }

        public IActionResult TollBooth()
        {
            var check = RequireAdmin();
            if (check != null) return check;
            return View();
        }

        [HttpPost]
        public IActionResult TollBooth(string plateNumber)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var vehicle = _db.Vehicles
                .Include(v => v.User)
                .FirstOrDefault(v => v.VehicleNumber == plateNumber);

            if (vehicle?.User == null)
            {
                TempData["Error"] = "No M-Tag registered for this plate number.";
                return View();
            }

            decimal tollAmount = 120;
            vehicle.User.CurrentBalance -= tollAmount;

            _db.WalletTransactions.Add(new WalletTransaction
            {
                UserID = vehicle.UserID,
                Amount = tollAmount,
                TransactionType = "TollDeduction",
                Description = "Toll deducted at Islamabad Interchange",
                TransactionDate = DateTime.Now
            });
            _db.SaveChanges();

            ViewBag.MTagID = vehicle.User.MTagNumber;
            ViewBag.Phone = vehicle.User.PhoneNumber ?? vehicle.User.Phone;
            ViewBag.Option = vehicle.User.DeliveryOption;
            ViewBag.Address = vehicle.User.DeliveryAddress ?? "N/A";
            ViewBag.RemBalance = vehicle.User.CurrentBalance.ToString("N2");
            ViewBag.PlateNumber = plateNumber;
            ViewBag.ScanSuccess = true;

            return View();
        }
    }
}
