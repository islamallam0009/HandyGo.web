using System.ComponentModel.DataAnnotations;

namespace HandyGo.web.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [MinLength(3)]
        [RegularExpression(@"^[a-zA-Z\u0621-\u064A\s]+$")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{11}$")]
        public string Phone { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }

        public string? Category { get; set; }
    }
}

