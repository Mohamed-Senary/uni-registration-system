namespace ViewModel
{
    public class TimetableViewModel
    {
        public List<CourseRegistrationViewModel> Registrations { get; set; } = new();
        public int TotalRegisteredHrs { get; set; }
    }
}
