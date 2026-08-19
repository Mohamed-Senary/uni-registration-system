namespace ViewModel
{
    public class CourseRegistrationViewModel
    {
        public int SectionId { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public int CreditHrs { get; set; }
        public List<TimeSlotViewModel> TimeSlots { get; set; } = new();
        public DateTime DateRegistered { get; set; }
    }
}
