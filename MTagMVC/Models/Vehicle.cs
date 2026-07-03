using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace MTagMVC.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleID { get; set; }
        public int? UserID { get; set; }

        [Required]
        public string? VehicleNumber { get; set; }
        public string? VehicleType { get; set; }
        public string? EngineNumber { get; set; }
        public string? ChassisNumber { get; set; }
        public string? RegCity { get; set; }
        public string? CardImagePath { get; set; }

        // ── NEW: physical stamped-number photos ──────────────────────────────
        public string? EnginePhotoPath { get; set; }
        public string? ChassisPhotoPath { get; set; }
        // ────────────────────────────────────────────────────────────────────

        [ForeignKey("UserID")]
        public User? User { get; set; }
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
