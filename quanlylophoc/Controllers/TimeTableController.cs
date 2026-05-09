using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quanlylophoc.Data;
using quanlylophoc.Models;

namespace quanlylophoc.Controllers
{
    [Authorize]
    public class TimetableController : Controller
    {
        private readonly AppDbContext _context;

        public TimetableController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. XEM THỜI KHÓA BIỂU
        // ==========================================
        public async Task<IActionResult> Index()
        {
            try
            {
                var query = _context.SubjectClasses
                    .Include(s => s.Subject)
                    .Include(s => s.Teacher)
                    .Include(s => s.Students)
                    .AsQueryable();

                var userName = User.Identity?.Name ?? "";

                if (User.IsInRole("Teacher"))
                {
                    query = query.Where(s => s.Teacher.TeacherCode == userName);
                }
                else if (User.IsInRole("Student"))
                {
                    // 🔥 CỰC KỲ QUAN TRỌNG: Tìm lớp mà MSSV của sinh viên này có trong danh sách
                    query = query.Where(s => s.Students.Any(st => st.StudentCode == userName));
                }

                var timetable = await query
                    .OrderBy(s => s.DayOfWeek)
                    .ThenBy(s => s.Lesson)
                    .ToListAsync();

                return View(timetable);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi hệ thống: {ex.Message}";
                return View(new List<SubjectClass>());
            }
        }

        // ==========================================
        // 2. TẠO LỚP HỌC & XẾP SINH VIÊN
        // ==========================================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateClass()
        {
            await LoadViewBags();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateClass(SubjectClass model)
        {
            if (await IsConflict(model))
            {
                await LoadViewBags();
                return View(model);
            }
            if (ModelState.IsValid)
            {
                _context.SubjectClasses.Add(model);
                await _context.SaveChangesAsync();
                if (model.TargetClassId.HasValue)
                    await AutoEnrollStudents(model.Id, model.TargetClassId.Value);
                return RedirectToAction(nameof(Index));
            }
            await LoadViewBags();
            return View(model);
        }

        // ĐÃ SỬA: Lấy thêm danh sách Lớp (AllClasses) để hiện trong Dropdown chọn lớp
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddStudents(int id)
        {
            var subClass = await _context.SubjectClasses
                .Include(s => s.Subject)
                .Include(s => s.Students)
                    .ThenInclude(st => st.Class) // Lấy thêm Lớp gốc của SV để hiện trên bảng
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subClass == null) return NotFound();

            ViewBag.AllStudents = await _context.Students.Include(s => s.Class).ToListAsync();
            ViewBag.AllClasses = await _context.Classes.ToListAsync(); // Gửi danh sách lớp qua View

            return View(subClass);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmAddStudent(int classId, int studentId)
        {
            var subClass = await _context.SubjectClasses
                .Include(s => s.Students)
                .FirstOrDefaultAsync(s => s.Id == classId);

            var student = await _context.Students.FindAsync(studentId);

            if (subClass != null && student != null && !subClass.Students.Any(s => s.Id == studentId))
            {
                subClass.Students.Add(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(AddStudents), new { id = classId });
        }

        // ĐÃ THÊM MỚI: Xử lý thêm toàn bộ sinh viên theo lớp gốc
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudentsByClass(int subjectClassId, int sourceClassId)
        {
            var subClass = await _context.SubjectClasses
                .Include(s => s.Students)
                .FirstOrDefaultAsync(s => s.Id == subjectClassId);

            if (subClass == null) return NotFound();

            // Lấy tất cả sinh viên thuộc lớp được chọn
            var studentsToAdd = await _context.Students
                .Where(s => s.ClassId == sourceClassId)
                .ToListAsync();

            int count = 0;
            foreach (var st in studentsToAdd)
            {
                if (!subClass.Students.Any(s => s.Id == st.Id))
                {
                    subClass.Students.Add(st);
                    count++;
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã thêm thành công {count} sinh viên vào lớp học phần.";

            return RedirectToAction(nameof(AddStudents), new { id = subjectClassId });
        }

        // ==========================================
        // 3. QUẢN LÝ ĐIỂM
        // ==========================================
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ManageGrades(int classId)
        {
            var subClass = await _context.SubjectClasses
                .Include(s => s.Subject)
                .Include(s => s.Teacher)
                .Include(s => s.Students)
                .FirstOrDefaultAsync(s => s.Id == classId);

            if (subClass == null) return NotFound();

            // Bảo mật: Giáo viên không được xem điểm lớp người khác
            if (User.IsInRole("Teacher") && subClass.Teacher?.TeacherCode != User.Identity.Name)
                return Forbid();

            ViewBag.Grades = await _context.Grades.Where(g => g.SubjectClassId == classId).ToListAsync();
            return View(subClass);
        }

        // ==========================================
        // 4. HELPERS & XEM ĐIỂM CÁ NHÂN (STUDENT)
        // ==========================================
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyGrades()
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentCode == User.Identity.Name);
            if (student == null) return NotFound();

            var myGrades = await _context.Grades
                .Include(g => g.Subject)
                .Include(g => g.SubjectClass).ThenInclude(sc => sc.Teacher)
                .Where(g => g.StudentId == student.Id)
                .ToListAsync();

            return View(myGrades);
        }

        private async Task<bool> IsConflict(SubjectClass model)
        {
            // Kiểm tra trùng tiết/phòng/giáo viên
            return await _context.SubjectClasses.AnyAsync(s =>
                (s.TeacherId == model.TeacherId || s.Room == model.Room) &&
                s.DayOfWeek == model.DayOfWeek &&
                s.Lesson == model.Lesson &&
                s.Id != model.Id);
        }

        private async Task LoadViewBags()
        {
            ViewBag.Subjects = await _context.Subjects.Where(s => s.IsOpen).ToListAsync();
            ViewBag.Teachers = await _context.Teachers.ToListAsync();
            ViewBag.Classes = await _context.Classes.ToListAsync();
        }

        private async Task AutoEnrollStudents(int subClassId, int classId)
        {
            var students = await _context.Students.Where(s => s.ClassId == classId).ToListAsync();
            var subClass = await _context.SubjectClasses.Include(s => s.Students).FirstOrDefaultAsync(s => s.Id == subClassId);

            if (subClass != null)
            {
                foreach (var st in students)
                {
                    if (!subClass.Students.Any(s => s.Id == st.Id))
                        subClass.Students.Add(st);
                }
                await _context.SaveChangesAsync();
            }
        }

        // ==========================================
        // 5. XEM DANH SÁCH SINH VIÊN CỦA LỚP HỌC PHẦN
        // ==========================================
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> StudentList(int id)
        {
            var subClass = await _context.SubjectClasses
                .Include(s => s.Subject)
                .Include(s => s.Teacher)
                .Include(s => s.Students)
                .ThenInclude(st => st.Class)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subClass == null)
            {
                return NotFound();
            }

            return View(subClass);
        }

        // ==========================================
        // 6. XÓA LỚP HỌC PHẦN KHỎI THỜI KHÓA BIỂU
        // ==========================================
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteClass(int id)
        {
            var subClass = await _context.SubjectClasses
                .Include(s => s.Students)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subClass == null) return NotFound();

            _context.SubjectClasses.Remove(subClass);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã xóa lớp học phần khỏi thời khóa biểu.";
            return RedirectToAction(nameof(Index));
        }
    }
}