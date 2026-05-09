namespace quanlylophoc.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public double Score { get; set; }

        public virtual Student Student { get; set; }
        public virtual Subject Subject { get; set; }
        public int SubjectClassId { get; set; } // Điểm của lớp học phần nào
        public virtual SubjectClass SubjectClass { get; set; }

        public double? ProgressScore { get; set; } // Điểm quá trình
        public double? ExamScore { get; set; }     // Điểm thi
    }
}
