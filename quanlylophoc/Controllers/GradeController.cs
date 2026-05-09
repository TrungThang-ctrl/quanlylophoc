using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using quanlylophoc.Data;
using quanlylophoc.Models;

namespace quanlylophoc.Controllers
{
    [Authorize]
    public class GradeController : Controller
    {
        private readonly AppDbContext _context;

        public GradeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var grades = from g in _context.Grades
                         join st in _context.Students on g.StudentId equals st.Id
                         join su in _context.Subjects on g.SubjectId equals su.Id
                         select new
                         {
                             g.Id,
                             StudentName = st.FullName,
                             SubjectName = su.SubjectName,
                             g.Score
                         };

            if (User.IsInRole("Student"))
            {
                var currentUsername = User.Identity.Name;
                grades = grades.Where(x => _context.Students.Any(s => s.StudentCode == currentUsername && s.FullName == x.StudentName));
            }

            return View(grades.ToList());
        }
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create()
        {
            ViewBag.Students = new SelectList(_context.Students.ToList(), "Id", "FullName");
            ViewBag.Subjects = new SelectList(_context.Subjects.ToList(), "Id", "SubjectName");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create(Grade grade)
        {
            _context.Grades.Add(grade);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var grade = _context.Grades.Find(id);
            if (grade != null)
            {
                _context.Grades.Remove(grade);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}