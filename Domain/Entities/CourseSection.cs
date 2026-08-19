using Shared.Domain;
namespace Domain.Entities
{
    public class CourseSection:BaseEntity
    {
        public int Capacity { get; set; } = 30;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public int SemesterId { get; set; }
        public Semester Semester { get; set; } = null!;
    }
}