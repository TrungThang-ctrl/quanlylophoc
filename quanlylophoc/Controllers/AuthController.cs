using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore; // Thêm cái này để dùng ToListAsync, FirstOrDefaultAsync
using quanlylophoc.Data;
using quanlylophoc.Models;

namespace quanlylophoc.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!";
                return View();
            }

            // 1. Kiểm tra tài khoản trong bảng Users
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Username.Trim() == username.Trim() && u.Password == password);

            if (user != null)
            {
                string userRole = user.Role?.Trim() ?? "Student";
                string fullNameDisplay = user.Username; // Mặc định nếu không tìm thấy tên thật

                // 2. 🔥 LOGIC MỚI: Truy tìm "Họ Tên" thật từ bảng Student hoặc Teacher
                if (string.Equals(userRole, "Student", StringComparison.OrdinalIgnoreCase))
                {
                    var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentCode == user.Username);
                    if (student != null) fullNameDisplay = student.FullName;
                }
                else if (string.Equals(userRole, "Teacher", StringComparison.OrdinalIgnoreCase))
                {
                    var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.TeacherCode == user.Username);
                    if (teacher != null) fullNameDisplay = teacher.FullName;
                }
                else if (string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    fullNameDisplay = "Quản trị viên";
                }

                // 3. Tạo danh sách Claims (Ví thông tin)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username), // MSSV dùng để lọc dữ liệu
                    new Claim(ClaimTypes.Role, userRole),      // Quyền truy cập
                    
                    // 🔥 QUAN TRỌNG: Nạp Họ Tên thật vào ví để Layout lấy ra hiển thị
                    new Claim("FullName", fullNameDisplay ?? user.Username)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
                });

                // 4. Điều hướng sau khi đăng nhập
                if (string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Student");
                }
                return RedirectToAction("Index", "Timetable");
            }

            ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        public IActionResult AccessDenied() => View();
    }
}