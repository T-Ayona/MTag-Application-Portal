using System.ComponentModel.DataAnnotations;

namespace MTagMVC.Models
{
    public class News
    {
        [Key]
        public int NewsID { get; set; }
        [Required]
        public string NewsTitle { get; set; } = "";
        [Required]
        public string NewsContent { get; set; } = "";
        public DateTime DatePosted { get; set; } = DateTime.Now;
    }
}