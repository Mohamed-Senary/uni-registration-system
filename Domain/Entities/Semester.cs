using Shared.Domain;
namespace Domain.Entities
{
    public class Semester : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public bool IsCurrent { get; set; }        
    }
}