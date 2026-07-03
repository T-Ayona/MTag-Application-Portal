using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace MTagMVC.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        public string? FullName { get; set; }
        public string? CNIC { get; set; }
        public string? Phone { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Password { get; set; }
        public string? Address { get; set; }
        public DateTime RegDate { get; set; } = DateTime.Now;
        public string Role { get; set; } = "User";
        public string? MTagNumber { get; set; }
        public string VehicleType { get; set; } = "Car";
        public string? TransactionID { get; set; }
        public decimal CurrentBalance { get; set; } = 0.00m;
        public string ApplicationStatus { get; set; } = "Not Applied";
        public string? RejectionReason { get; set; }
        public DateTime? AppliedDate { get; set; }
        public string? PhoneNumber { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? DeliveryOption { get; set; }
        public string? FaceSignature { get; set; }
        public bool IsFaceUnlockEnabled { get; set; } = false;
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();
    }
}