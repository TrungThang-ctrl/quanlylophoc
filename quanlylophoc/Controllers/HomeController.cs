using Microsoft.AspNetCore.Mvc;
using quanlylophoc.Data;
using quanlylophoc.Models;
using System.Linq;
using System.Security.Claims;

namespace quanlylophoc.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Lấy Role để hiển thị cá nhân hóa trên Dashboard (nếu cần)
            var userRole = User.Claims.FirstOrDefault(c => c.Type == "UserRole")?.Value?.Trim();
            ViewBag.UserRole = userRole;

            // Đảm bảo các con số luôn có giá trị, tránh bị Null làm trắng trang
            var dashboardData = new DashboardViewModel
            {
                TotalStudents = _context.Students != null ? _context.Students.Count() : 0,
                TotalClasses = _context.Classes != null ? _context.Classes.Count() : 0,
                OpenSubjects = _context.Subjects != null ? _context.Subjects.Count() : 0,
                NewNotifications = 5 // Số giả định hoặc lấy từ bảng Notifications nếu có
            };

            return View(dashboardData);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}