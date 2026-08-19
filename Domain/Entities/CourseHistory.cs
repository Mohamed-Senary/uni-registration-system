using Shared.Domain;

namespace Domain.Entities
{
    public class CourseHistory : BaseEntity
    {
        //COURSE+SEMESTER+STUDENT are UNIQUE
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public int SemesterId { get; set; }
        public Semester Semester { get; set; } = null!;

        public Grade Grade { get; set; }
    }

    public enum Grade
    {
        A,
        B,
        C,
        F,
        W,
        U
    }
}