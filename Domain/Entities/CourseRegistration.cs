using Shared.Domain;
namespace Domain.Entities
{
    public class CourseRegistration : BaseEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseSectionId { get; set; }
        public CourseSection CourseSection { get; set; } = null!;
    }
}