using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTagMVC.Models
{
    public class Complaint
    {
        [Key]
        public int ComplaintID { get; set; }
        public int? UserID { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }
        public string Status { get; set; } = "Open";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [ForeignKey("UserID")]
        public User? User { get; set; }
    }
}