using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UMS_MVC.Domain.Entities;

namespace UMS_MVC.Data.Configuration
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.ToTable("Enrollments");

            builder.HasKey(e => e.Id);

            builder.HasIndex(e => new { e.StudentId, e.CourseId })
                .IsUnique();

            builder.Property(e => e.EnrolledOn)
                .IsRequired();
        }
    }
}
