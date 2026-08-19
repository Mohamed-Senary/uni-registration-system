using Shared.Domain;
namespace Domain.Entities
{
    public class DepartmentCoursePlan : BaseEntity
    {
        public int DepartmentId { get; set; }
        //COURSE + DEPT must be UNIQUE 
        public Department Department { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public int Period { get; set; }        
    }
}