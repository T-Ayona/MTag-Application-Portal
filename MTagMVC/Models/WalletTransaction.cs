using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTagMVC.Models
{
    public class WalletTransaction
    {
        [Key]
        public int TransactionID { get; set; }
        public int? UserID { get; set; }
        public decimal? Amount { get; set; }
        public string? TransactionType { get; set; }
        public string? Description { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        [ForeignKey("UserID")]
        public User? User { get; set; }
    }
}