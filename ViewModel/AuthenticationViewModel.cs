namespace ViewModel
{
    public class AuthenticationViewModel
    {
        public string Token { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string CollegeName { get; set; } = string.Empty;
        public int Period { get; set; }
    }
}
