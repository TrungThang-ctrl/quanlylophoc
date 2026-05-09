using System.Linq;
using System.Threading.Tasks; // Thêm thư viện này để dùng async/await
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Thêm thư viện này để dùng ToListAsync
using quanlylophoc.Data;
using quanlylophoc.Models;

namespace quanlylophoc.Controllers
{
    [Authorize]
    public class ClassController : Controller
    {
        private readonly AppDbContext _context;

        public ClassController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Chuyển sang dùng Async để tối ưu hiệu suất truy vấn Database
        public async Task<IActionResult> Index()
        {
            var classes = await _context.Classes.ToListAsync();
            return View(classes);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // 2. Thêm bảo mật chống giả mạo Request (CSRF)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Class model)
        {
            // 3. LỖI NGHIÊM TRỌNG Ở BẢN CŨ CỦA BẠN: Thiếu kiểm tra ModelState
            if (ModelState.IsValid)
            {
                _context.Classes.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); // Dùng nameof() để tránh gõ sai chính tả tên hàm
            }

            // Nếu dữ liệu nhập vào bị lỗi (ví dụ để trống tên lớp), trả lại form để nhập lại
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var lop = await _context.Classes.FindAsync(id);
            if (lop != null)
            {
                _context.Classes.Remove(lop);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}