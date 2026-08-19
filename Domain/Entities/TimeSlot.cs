using Shared.Domain;
namespace Domain.Entities
{
    public class TimeSlot:BaseEntity
    {
        public DayOfWeek Day { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string InstructorName { get; set; } = string.Empty;

        public int CourseSectionId { get; set; }
        public CourseSection CourseSection { get; set; } = null!;  
    }
}