using Microsoft.AspNetCore.Mvc;

namespace quanlylophoc.Models
{
    public class DashboardViewModel : Controller
    {
        public int TotalStudents { get; set; }
        public int TotalClasses { get; set; }
        public int OpenSubjects { get; set; }
        public int NewNotifications { get; set; }
        public IActionResult Index()
        {
            return View();
        }
    }
}
