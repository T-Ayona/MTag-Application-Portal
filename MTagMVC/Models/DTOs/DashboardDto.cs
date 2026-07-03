using MTagMVC.Models;

namespace MTagMVC.Models.DTOs
{
    public class DashboardDto
    {
        public string FullName { get; set; } = "";
        public decimal CurrentBalance { get; set; }
        public string ApplicationStatus { get; set; } = "Not Applied";
        public string MTagNumber { get; set; } = "N/A";
        public List<Vehicle> Vehicles { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
    }
}