using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTagMVC.Models
{
    public class SystemLog
    {
        [Key]
        public int LogID { get; set; }
        public int? AdminID { get; set; }
        public string? ActionType { get; set; }
        public string? Details { get; set; }
        public DateTime LogDate { get; set; } = DateTime.Now;
        [ForeignKey("AdminID")]
        public Admin? Admin { get; set; }
    }
}