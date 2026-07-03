using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MTagMVC.Data;
using MTagMVC.Models;
using MTagMVC.Models.DTOs;
using MTagMVC.Services;
using System.Linq;
using System.Text;

namespace MTagMVC.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly EmailService _emailService;
        private readonly GeminiVisionService _gemini;

        public UserController(
            AppDbContext db,
            IWebHostEnvironment env,
            EmailService emailService,
            GeminiVisionService gemini)
        {
            _db = db;
            _env = env;
            _emailService = emailService;
            _gemini = gemini;
        }

        private int? GetUserId() => HttpContext.Session.GetInt32("userid");

        private IActionResult RequireUser()
        {
            if (GetUserId() == null || HttpContext.Session.GetString("role") != "User")
                return RedirectToAction("Login", "Account");
            return null!;
        }

        // ════════════════════════════════════════════════════════════════════
        // DASHBOARD
        // ════════════════════════════════════════════════════════════════════
        public IActionResult Dashboard()
        {
            var check = RequireUser();
            if (check != null) return check;

            int uid = GetUserId()!.Value;
            var user = _db.Users.Find(uid);
            if (user == null) return RedirectToAction("Login", "Account");

            var vehicles = _db.Vehicles.Where(v => v.UserID == uid).ToList();
            var notifications = _db.Notifications
                .Where(n => n.UserID == uid && !n.IsDismissedFromDashboard)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            var dto = new DashboardDto
            {
                FullName = user.FullName ?? "",
                CurrentBalance = user.CurrentBalance,
                ApplicationStatus = string.IsNullOrEmpty(user.ApplicationStatus) ? "Not Applied" : user.ApplicationStatus,
                MTagNumber = string.IsNullOrEmpty(user.MTagNumber) ? "N/A" : user.MTagNumber,
                Vehicles = vehicles,
                Notifications = notifications
            };
            return View(dto);
        }

        [HttpPost]
        public IActionResult DismissNotification(int notificationId)
        {
            var n = _db.Notifications.Find(notificationId);
            if (n != null && n.UserID == GetUserId())
            {
                n.IsDismissedFromDashboard = true;
                _db.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult DismissNotificationBell(int notificationId)
        {
            var n = _db.Notifications.Find(notificationId);
            if (n != null && n.UserID == GetUserId())
            {
                n.IsRead = true;
                _db.SaveChanges();
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        // ════════════════════════════════════════════════════════════════════
        // ADD VEHICLE — GET
        // ════════════════════════════════════════════════════════════════════
        public IActionResult AddVehicle()
        {
            var check = RequireUser();
            if (check != null) return check;
            return View();
        }

        // ════════════════════════════════════════════════════════════════════
        // GEMINI VERIFY ENDPOINT
        // POST /User/VerifyVehiclePhotos
        // ════════════════════════════════════════════════════════════════════
        [HttpPost]
        [DisableRequestSizeLimit]                                        // ← FIX: removes request size cap
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]        // ← FIX: allows up to 100 MB
        public async Task<IActionResult> VerifyVehiclePhotos(
            string engineNumber,
            string chassisNumber,
            IFormFile? fileEnginePhoto,
            IFormFile? fileChassisPhoto)
        {
            var check = RequireUser();
            if (check != null) return Json(new { ok = false, message = "Not authenticated." });

            var errors = new List<string>();
            var details = new Dictionary<string, object>();

            // ── Verify engine photo FIRST ─────────────────────────────────────
            if (fileEnginePhoto != null && fileEnginePhoto.Length > 0)
            {
                var r = await _gemini.VerifyStampedNumberAsync(fileEnginePhoto, engineNumber, "engine");
                details["engine"] = new
                {
                    isPhysicalStamp = r.IsPhysicalStamp,
                    extractedText = r.ExtractedText,
                    matches = r.NumberMatches,
                    message = r.Message
                };
                if (!r.IsPhysicalStamp)
                    errors.Add("Engine photo: " + r.Message);
                else if (!r.NumberMatches)
                    errors.Add($"Engine number mismatch — photo shows '{r.ExtractedText}', entered '{engineNumber}'.");
            }
            else
            {
                errors.Add("Engine number photo is required.");
            }

            // ── DELAY between the two Gemini calls to avoid 429 rate limit ────
            await Task.Delay(5000); // wait 5 seconds before second call

            // ── Verify chassis photo SECOND ───────────────────────────────────
            if (fileChassisPhoto != null && fileChassisPhoto.Length > 0)
            {
                var r = await _gemini.VerifyStampedNumberAsync(fileChassisPhoto, chassisNumber, "chassis");
                details["chassis"] = new
                {
                    isPhysicalStamp = r.IsPhysicalStamp,
                    extractedText = r.ExtractedText,
                    matches = r.NumberMatches,
                    message = r.Message
                };
                if (!r.IsPhysicalStamp)
                    errors.Add("Chassis photo: " + r.Message);
                else if (!r.NumberMatches)
                    errors.Add($"Chassis number mismatch — photo shows '{r.ExtractedText}', entered '{chassisNumber}'.");
            }
            else
            {
                errors.Add("Chassis number photo is required.");
            }

            if (errors.Count > 0)
                return Json(new { ok = false, message = string.Join(" | ", errors), details });

            return Json(new { ok = true, message = "Engine and chassis photos verified successfully.", details });
        }

        // ════════════════════════════════════════════════════════════════════
        // ADD VEHICLE — POST
        // ════════════════════════════════════════════════════════════════════
        [HttpPost]
        [DisableRequestSizeLimit]                                        // ← FIX: also on AddVehicle
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]        // ← FIX: allows up to 100 MB
        public async Task<IActionResult> AddVehicle(
            string vehicleNumber,
            string vehicleType,
            string engineNumber,
            string chassisNumber,
            string regCity,
            IFormFile? fileRegCard,
            IFormFile? fileEnginePhoto,
            IFormFile? fileChassisPhoto)
        {
            var check = RequireUser();
            if (check != null) return check;

            if (fileRegCard == null || fileRegCard.Length == 0)
            {
                TempData["Error"] = "Please upload the registration card image to proceed.";
                return View();
            }
            if (fileEnginePhoto == null || fileEnginePhoto.Length == 0)
            {
                TempData["Error"] = "Please upload the engine number photo to proceed.";
                return View();
            }
            if (fileChassisPhoto == null || fileChassisPhoto.Length == 0)
            {
                TempData["Error"] = "Please upload the chassis number photo to proceed.";
                return View();
            }

            string uploadsFolder = Path.Combine(_env.WebRootPath, "Uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            // ── Save registration card ────────────────────────────────────────
            string regCardName = Guid.NewGuid() + Path.GetExtension(fileRegCard.FileName);
            string regCardPath = Path.Combine(uploadsFolder, regCardName);
            using (var s = new FileStream(regCardPath, FileMode.Create))
                await fileRegCard.CopyToAsync(s);

            // ── Save engine photo ─────────────────────────────────────────────
            string engineFolder = Path.Combine(uploadsFolder, "EnginePhotos");
            if (!Directory.Exists(engineFolder)) Directory.CreateDirectory(engineFolder);
            string engineName = Guid.NewGuid() + Path.GetExtension(fileEnginePhoto.FileName);
            string enginePath = Path.Combine(engineFolder, engineName);
            using (var s = new FileStream(enginePath, FileMode.Create))
                await fileEnginePhoto.CopyToAsync(s);

            // ── Save chassis photo ────────────────────────────────────────────
            string chassisFolder = Path.Combine(uploadsFolder, "ChassisPhotos");
            if (!Directory.Exists(chassisFolder)) Directory.CreateDirectory(chassisFolder);
            string chassisName = Guid.NewGuid() + Path.GetExtension(fileChassisPhoto.FileName);
            string chassisPath = Path.Combine(chassisFolder, chassisName);
            using (var s = new FileStream(chassisPath, FileMode.Create))
                await fileChassisPhoto.CopyToAsync(s);

            var vehicle = new Vehicle
            {
                UserID = GetUserId(),
                VehicleNumber = vehicleNumber,
                VehicleType = vehicleType,
                EngineNumber = engineNumber,
                ChassisNumber = chassisNumber,
                RegCity = regCity,
                CardImagePath = "~/Uploads/" + regCardName,
                EnginePhotoPath = "~/Uploads/EnginePhotos/" + engineName,
                ChassisPhotoPath = "~/Uploads/ChassisPhotos/" + chassisName
            };
            _db.Vehicles.Add(vehicle);
            _db.SaveChanges();

            TempData["Success"] = "Your vehicle has been added successfully!";
            return RedirectToAction("Dashboard");
        }

        // ════════════════════════════════════════════════════════════════════
        // APPLY M-TAG — GET
        // ════════════════════════════════════════════════════════════════════
        public IActionResult ApplyMTag()
        {
            var check = RequireUser();
            if (check != null) return check;
            int uid = GetUserId()!.Value;
            var vehicles = _db.Vehicles
                .Where(v => v.UserID == uid)
                .Select(v => new { v.VehicleID, Display = v.VehicleNumber + " (" + v.VehicleType + ")" })
                .ToList();
            ViewBag.Vehicles = vehicles;
            return View();
        }

        // ── ApplyMTag POST ────────────────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> ApplyMTag(
            int vehicleId,
            string phone,
            string receivingMethod,
            string? transactionId,
            string? deliveryAddress,
            IFormFile? fuCNIC)
        {
            var check = RequireUser();
            if (check != null) return check;

            int uid = GetUserId()!.Value;

            if (fuCNIC == null || fuCNIC.Length == 0)
            {
                TempData["Error"] = "Please upload your CNIC Image for verification.";
                return RedirectToAction("ApplyMTag");
            }

            string cnicFolder = Path.Combine(_env.WebRootPath, "Uploads", "CNICs");
            if (!Directory.Exists(cnicFolder)) Directory.CreateDirectory(cnicFolder);

            string cnicFile = "CNIC_" + uid + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(fuCNIC.FileName);
            string cnicPath = Path.Combine(cnicFolder, cnicFile);
            using (var stream = new FileStream(cnicPath, FileMode.Create))
                await fuCNIC.CopyToAsync(stream);

            string dbCnicPath = "~/Uploads/CNICs/" + cnicFile;
            bool isDelivery = receivingMethod == "Delivery";

            var user = _db.Users.Find(uid);
            if (user != null)
            {
                user.ApplicationStatus = "Pending";
                user.TransactionID = isDelivery ? transactionId : "FREE-PICKUP";
                user.PhoneNumber = phone;
                user.DeliveryOption = receivingMethod;
                user.DeliveryAddress = isDelivery ? deliveryAddress : null;
                user.AppliedDate = DateTime.Now;
            }

            var app = new Application
            {
                UserID = uid,
                VehicleID = vehicleId,
                Status = "Pending",
                AppDate = DateTime.Now,
                CNICImagePath = dbCnicPath,
                ReceivingMethod = receivingMethod,
                TransactionID = isDelivery ? transactionId : null,
                PhoneNumber = phone,
                DeliveryAddress = isDelivery ? deliveryAddress : null
            };
            _db.Applications.Add(app);
            _db.SaveChanges();

            if (user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendApplicationSubmittedEmail(user.Email, user.FullName ?? "Applicant");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Email Error] Submitted email failed: {ex.Message}");
                    }
                });
            }

            TempData["Success"] = "Your M-Tag request is now pending review. A confirmation email has been sent to your registered email address.";
            return RedirectToAction("Dashboard");
        }

        // ════════════════════════════════════════════════════════════════════
        // APPLICATION STATUS & DETAILS
        // ════════════════════════════════════════════════════════════════════
        public IActionResult ApplicationStatus()
        {
            var check = RequireUser();
            if (check != null) return check;
            int uid = GetUserId()!.Value;
            var apps = _db.Applications
                .Where(a => a.UserID == uid)
                .Include(a => a.Vehicle)
                .OrderByDescending(a => a.AppDate)
                .ToList();
            return View(apps);
        }

        public IActionResult ViewApplicationDetails(int appId)
        {
            var role = HttpContext.Session.GetString("role");
            if (role == null) return RedirectToAction("Login", "Account");

            Application? app;
            if (role == "Admin")
            {
                app = _db.Applications
                    .Include(a => a.Vehicle)
                    .Include(a => a.User)
                    .FirstOrDefault(a => a.ApplicationID == appId);
            }
            else
            {
                int uid = GetUserId()!.Value;
                app = _db.Applications
                    .Include(a => a.Vehicle)
                    .Include(a => a.User)
                    .FirstOrDefault(a => a.ApplicationID == appId && a.UserID == uid);
            }

            if (app == null) return RedirectToAction("ManageApplications", "Admin");
            return View("~/Views/User/ViewApplicationDetails.cshtml", app);
        }

        public IActionResult PrintReceipt(int appId)
        {
            var role = HttpContext.Session.GetString("role");
            if (role == null) return RedirectToAction("Login", "Account");

            Application? app;
            if (role == "Admin")
            {
                app = _db.Applications
                    .Include(a => a.Vehicle)
                    .Include(a => a.User)
                    .FirstOrDefault(a => a.ApplicationID == appId);
            }
            else
            {
                int uid = GetUserId()!.Value;
                app = _db.Applications
                    .Include(a => a.Vehicle)
                    .Include(a => a.User)
                    .FirstOrDefault(a => a.ApplicationID == appId && a.UserID == uid);
            }

            if (app == null) return RedirectToAction("ApplicationStatus");
            return View("~/Views/User/PrintReceipt.cshtml", app);
        }

        // ════════════════════════════════════════════════════════════════════
        // RECHARGE
        // ════════════════════════════════════════════════════════════════════
        public IActionResult Recharge()
        {
            var check = RequireUser();
            if (check != null) return check;
            return View();
        }

        [HttpPost]
        public IActionResult Recharge(decimal amount, string paymentMethod)
        {
            var check = RequireUser();
            if (check != null) return check;
            int uid = GetUserId()!.Value;
            var user = _db.Users.Find(uid);
            if (user == null) return RedirectToAction("Login", "Account");

            user.CurrentBalance += amount;
            _db.WalletTransactions.Add(new WalletTransaction
            {
                UserID = uid,
                Amount = amount,
                TransactionType = "Recharge",
                Description = "Online Top-up of " + amount + " PKR",
                TransactionDate = DateTime.Now
            });
            _db.SaveChanges();
            TempData["Success"] = "Your balance has been updated and recorded in history.";
            return RedirectToAction("Dashboard");
        }

        // ════════════════════════════════════════════════════════════════════
        // TRANSACTION HISTORY
        // ════════════════════════════════════════════════════════════════════
        public IActionResult TransactionHistory()
        {
            var check = RequireUser();
            if (check != null) return check;
            int uid = GetUserId()!.Value;
            var history = _db.WalletTransactions
                .Where(w => w.UserID == uid)
                .OrderByDescending(w => w.TransactionDate)
                .ToList();
            return View(history);
        }

        public IActionResult ExportTransactionHistory()
        {
            var check = RequireUser();
            if (check != null) return check;

            int uid = GetUserId()!.Value;
            var history = _db.WalletTransactions
                .Where(w => w.UserID == uid)
                .OrderByDescending(w => w.TransactionDate)
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine("Date & Time,Description,Type,Amount (PKR)");
            foreach (var t in history)
            {
                string date = t.TransactionDate.ToString("dd MMM yyyy, hh:mm tt");
                string desc = "\"" + (t.Description ?? "").Replace("\"", "\"\"") + "\"";
                string type = t.TransactionType ?? "";
                string sign = t.TransactionType == "Recharge" ? "+" : "-";
                string amount = sign + (t.Amount?.ToString("N2") ?? "0.00");
                sb.AppendLine($"{date},{desc},{type},{amount}");
            }

            byte[] fileBytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            string fileName = "MTag_Transactions_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            return File(fileBytes, "text/csv", fileName);
        }

        // ════════════════════════════════════════════════════════════════════
        // COMPLAINTS
        // ════════════════════════════════════════════════════════════════════
        public IActionResult RegisterComplaint()
        {
            var check = RequireUser();
            if (check != null) return check;
            return View();
        }

        [HttpPost]
        public IActionResult RegisterComplaint(string subject, string message)
        {
            var check = RequireUser();
            if (check != null) return check;
            int uid = GetUserId()!.Value;

            _db.Complaints.Add(new Complaint
            {
                UserID = uid,
                Subject = subject,
                Message = message,
                Status = "Open",
                CreatedAt = DateTime.Now
            });
            _db.SaveChanges();

            TempData["Success"] = "Your complaint has been submitted. We will respond within 1 week.";
            return RedirectToAction("Dashboard");
        }
    }
}