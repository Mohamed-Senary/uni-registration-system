using Shared.Domain;
namespace Domain.Entities
{
    public class DepartmentSemesterRegistration : BaseEntity
    {
        public int DepartmentId { get; set; }
        
        //DEPT+ SEMESTER must be UNIQUE
        public Department Department { get; set; } = null!;

        public int SemesterId { get; set; }
        public Semester Semester { get; set; } = null!;

        public bool IsOpen { get; set; }
        public DateTime RegOpenFrom { get; set; }
        public DateTime RegOpenTo { get; set; }        
    }
}