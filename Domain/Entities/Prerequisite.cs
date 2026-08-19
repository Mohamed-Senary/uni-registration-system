using Shared.Domain;
namespace Domain.Entities
{
    public class Prerequisite : BaseEntity
    {
        public int Course1Id { get; set; }
        public Course Course1 { get; set; } = null!;

        //Course 1 DEPENDS ON Course 2
        //COURSE1Id + COURSE2Id MUST be UNIQUE
        public int Course2Id { get; set; }
        public Course Course2 { get; set; } = null!;
    }
}