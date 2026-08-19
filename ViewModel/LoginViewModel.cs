using System.ComponentModel.DataAnnotations;

namespace ViewModel
{
    public class LoginViewModel
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public string Pin { get; set; } = string.Empty;
    }
}
