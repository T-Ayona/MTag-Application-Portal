using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTagMVC.Models
{
    public class Notification
    {
        [Key]
        public int NotificationID { get; set; }
        public int? UserID { get; set; }
        public string? Message { get; set; }
        public bool IsRead { get; set; } = false;
        public bool IsDismissedFromDashboard { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [ForeignKey("UserID")]
        public User? User { get; set; }
    }
}