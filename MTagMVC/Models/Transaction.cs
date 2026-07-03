using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTagMVC.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionID { get; set; }
        public int? UserID { get; set; }
        public string? VehicleNumber { get; set; }
        public decimal? Amount { get; set; }
        public string? TransactionType { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Location { get; set; } = "Islamabad Interchange";
        [ForeignKey("UserID")]
        public User? User { get; set; }
    }
}