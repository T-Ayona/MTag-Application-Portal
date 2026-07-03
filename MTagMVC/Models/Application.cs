using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTagMVC.Models
{
    public class Application
    {
        [Key]
        public int ApplicationID { get; set; }
        public int? UserID { get; set; }
        public int? VehicleID { get; set; }
        public string? AppType { get; set; }
        public string Status { get; set; } = "Pending";
        public string? DeliveryAddress { get; set; }
        public DateTime AppDate { get; set; } = DateTime.Now;
        public string? CNICImagePath { get; set; }
        public string? ReceivingMethod { get; set; }
        public string? TransactionID { get; set; }
        public string? PhoneNumber { get; set; }
        public string? MTagID { get; set; }
        [ForeignKey("UserID")]
        public User? User { get; set; }
        [ForeignKey("VehicleID")]
        public Vehicle? Vehicle { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}