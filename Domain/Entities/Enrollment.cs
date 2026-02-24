namespace UMS_MVC.Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public Student Student { get; set; }
        public Course Course { get; set; }

        public DateTime EnrolledOn { get; set; } = DateTime.Now;
    }
}
