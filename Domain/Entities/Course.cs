using Shared.Domain;
namespace Domain.Entities
{
    public class Course : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int CreditHrs {get; set;}
    }
}