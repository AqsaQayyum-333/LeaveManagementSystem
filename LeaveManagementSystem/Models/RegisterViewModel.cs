using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class RegisterViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required, DataType(DataType.Password), Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string Department { get; set; }

        [Required]
        public string Designation { get; set; }
    }
}
