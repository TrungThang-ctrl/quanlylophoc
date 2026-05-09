using System.Diagnostics;

namespace quanlylophoc.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string StudentCode { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; } 

        // Khóa ngoại nối sang bảng Lớp
        public int ClassId { get; set; }
        public virtual Class Class { get; set; }
        public virtual ICollection<Grade> Grades { get; set; }
    }
}
