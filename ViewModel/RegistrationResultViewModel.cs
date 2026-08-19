namespace ViewModel
{
    public class RegistrationResultViewModel
    {
        public CourseRegistrationViewModel Registration { get; set; } = new();
        public int TotalRegisteredHrs { get; set; }
    }
}
