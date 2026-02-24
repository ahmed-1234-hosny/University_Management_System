namespace UMS_MVC.Domain.Entities
{
    public class Course : BaseEntity
    {
        public string Title { get; set; }
        public int Credit { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
