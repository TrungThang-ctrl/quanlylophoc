namespace quanlylophoc.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string SubjectName { get; set; }
        public bool IsOpen { get; set; } = true;
        public int Credits { get; set; }
        public virtual ICollection<Grade> Grades { get; set; }
    }
}
