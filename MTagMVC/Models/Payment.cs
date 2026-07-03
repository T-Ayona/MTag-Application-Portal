using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MTagMVC.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }
        public int? ApplicationID { get; set; }
        public decimal? Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public string? TransactionID { get; set; }
        public string? ProofPath { get; set; }
        public string PaymentStatus { get; set; } = "Unverified";
        [ForeignKey("ApplicationID")]
        public Application? Application { get; set; }
    }
}