using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quanlylophoc.Data;
using quanlylophoc.Models;
using System.Linq;
using System.Threading.Tasks;

namespace quanlylophoc.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // 1. TRANG CHỦ CỦA QUẢN LÝ SINH VIÊN
        public async Task<IActionResult> Index(string searchString)
        {
            if (User.IsInRole("Teacher"))
            {
                var dashboardData = new DashboardViewModel
                {
                    TotalStudents = _context.Students.Count(),
                    TotalClasses = _context.Classes.Count(),
                    OpenSubjects = _context.Subjects.Count(),
                    NewNotifications = 5
                };

                return View("Dashboard", dashboardData);
            }

            var query = _context.Students.Include(s => s.Class).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.FullName.Contains(searchString) || s.StudentCode.Contains(searchString));
            }

            return View("Index", await query.ToListAsync());
        }

        // 2. TRANG DANH SÁCH SINH VIÊN 
        public async Task<IActionResult> DanhSach(string searchString)
        {
            var query = _context.Students.Include(s => s.Class).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.FullName.Contains(searchString) || s.StudentCode.Contains(searchString));
            }

            return View(await query.ToListAsync());
        }

        // 3. THÊM SINH VIÊN - Hiển thị Form
        [Authorize(Roles = "Teacher")]
        public IActionResult Create()
        {
            return View();
        }

        // 3. THÊM SINH VIÊN - Xử lý lưu Database
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(DanhSach));
            }
            return View(student);
        }

        // 4. XÓA SINH VIÊN 
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}