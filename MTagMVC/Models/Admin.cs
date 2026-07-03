using System.ComponentModel.DataAnnotations;

namespace MTagMVC.Models
{
    public class Admin
    {
        [Key]
        public int AdminID { get; set; }
        public string? AdminName { get; set; }
        [Required]
        public string? AdminEmail { get; set; }
        [Required]
        public string? AdminPassword { get; set; }
        public ICollection<SystemLog> SystemLogs { get; set; } = new List<SystemLog>();
    }
}