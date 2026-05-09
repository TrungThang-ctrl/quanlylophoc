using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quanlylophoc.Data;
using quanlylophoc.Models;

namespace quanlylophoc.Controllers
{
    [Authorize]
    public class ClassManagementController : Controller
    {
        private readonly AppDbContext _context;

        public ClassManagementController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Teacher, Student")]
        public IActionResult Index()
        {
            return View();
        }

        // 1. Trang hiển thị form để sửa điểm (GET)
        [Authorize(Roles = "Teacher")]
        [HttpGet]
        public async Task<IActionResult> EditPoint(int id) // id này là ID của bảng Grade
        {
            // TÌM TRONG BẢNG GRADES: Kèm theo thông tin Sinh viên và Môn học để view hiển thị được tên
            var grade = await _context.Grades
                                      .Include(g => g.Student)
                                      .Include(g => g.Subject)
                                      .FirstOrDefaultAsync(g => g.Id == id);

            if (grade == null) return NotFound();

            return View(grade); // Trả về đối tượng Grade
        }

        // 2. Trang xử lý lưu điểm (POST)
        [Authorize(Roles = "Teacher")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPoint(int id, double newScore) // Tham số nhận vào là newScore
        {
            // TÌM LẠI TRONG BẢNG GRADES
            var grade = await _context.Grades.FindAsync(id);

            if (grade != null)
            {
                // Gọi ĐÚNG thuộc tính Score của bảng Grade
                grade.Score = newScore;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return NotFound();
        }

    }
}