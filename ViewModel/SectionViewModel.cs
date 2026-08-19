namespace ViewModel
{
    public class SectionViewModel
    {
        public int SectionId { get; set; }
        public int Capacity { get; set; }
        public int EnrolledCount { get; set; }
        public List<TimeSlotViewModel> TimeSlots { get; set; } = new();
    }

    public class TimeSlotViewModel
    {
        public DayOfWeek Day { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string InstructorName { get; set; } = string.Empty;
    }
}