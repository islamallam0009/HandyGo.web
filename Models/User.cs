using System.ComponentModel.DataAnnotations;

namespace HandyGo.web.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        [RegularExpression(@"^[a-zA-Z\u0621-\u064A\s]+$",
            ErrorMessage = "الاسم يجب أن يحتوي على حروف فقط")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{11}$",
            ErrorMessage = "رقم الهاتف يجب أن يكون 11 رقم")]
        public string Phone { get; set; }

        [Required]
        [MinLength(8)]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } // Client / Technician

        public string? Category { get; set; } // Plumber / Electrician / AC

        public string? ImagePath { get; set; }

        public string? Skills { get; set; }

        public string? Certificates { get; set; }
    }
}
