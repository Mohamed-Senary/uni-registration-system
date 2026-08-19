using Shared.Domain;
namespace Domain.Entities
{
    public class Student : BaseEntity
    {
        public string PasswordHash { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public int Period { get; set; }
        public StudentStatus Status { get; set; }
    }

    public enum StudentStatus
    {
        Regular,
        Graduate,
        Withdrawn,
        Dismissed
    }
}