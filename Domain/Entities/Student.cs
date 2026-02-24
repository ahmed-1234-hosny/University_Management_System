using UMS_MVC.Domain.Enums;

namespace UMS_MVC.Domain.Entities
{
    public class Student : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public StudentStatus StudentStatus { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
