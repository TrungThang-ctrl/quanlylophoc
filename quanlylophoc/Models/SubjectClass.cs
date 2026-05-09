using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace quanlylophoc.Models
{
    public class SubjectClass
    {
        public int Id { get; set; }

        [Display(Name = "Tên lớp học phần")]
        public string SubjectClassName { get; set; }

        public int SubjectId { get; set; }

        [ValidateNever] // Bỏ qua kiểm tra lỗi này khi Submit Form
        public virtual Subject? Subject { get; set; }

        public int TeacherId { get; set; }

        // 🔥 SỬA Ở ĐÂY: Đổi từ User sang Teacher để EF hiểu là Khóa ngoại trỏ sang bảng Teachers
        [ValidateNever]
        public virtual Teacher? Teacher { get; set; }

        public string Room { get; set; }
        public int DayOfWeek { get; set; }
        public string Lesson { get; set; }

        public int? TargetClassId { get; set; }

        [ValidateNever] // Bỏ qua kiểm tra lỗi này khi Submit Form
        public virtual ICollection<Student>? Students { get; set; }
    }
}