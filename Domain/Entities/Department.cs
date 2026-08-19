using Shared.Domain;
namespace Domain.Entities
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public int CollegeId { get; set; }
        public College College { get; set; } = null!;
    }
}