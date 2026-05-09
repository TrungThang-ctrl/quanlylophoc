using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using quanlylophoc.Data;
using quanlylophoc.Models;

namespace quanlylophoc.Controllers
{
    [Authorize]
    public class SubjectController : Controller
    {
        private readonly AppDbContext _context;

        public SubjectController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Chuyển sang dùng Bất đồng bộ (Async/Await) để web chạy mượt hơn
        public async Task<IActionResult> Index()
        {
            var subjects = await _context.Subjects.ToListAsync();
            return View(subjects);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken] // 2. Bảo mật: Chống tấn công giả mạo (CSRF)
        public async Task<IActionResult> Create(Subject model)
        {
            // 3. BẮT BUỘC: Kiểm tra dữ liệu form nhập vào có hợp lệ không
            if (ModelState.IsValid)
            {
                _context.Subjects.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); // Dùng nameof() cho chuẩn xác
            }

            // Nếu form lỗi (VD: để trống tên môn), trả lại form kèm thông báo lỗi
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            // Tối ưu tốc độ tìm kiếm bằng FindAsync
            var sub = await _context.Subjects.FindAsync(id);
            if (sub != null)
            {
                _context.Subjects.Remove(sub);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}