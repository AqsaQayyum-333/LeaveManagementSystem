using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string CNIC { get; set; }
        [Required]
        public string Email { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public bool IsActive { get; set; }
        public string IdentityUserId { get; set; }

        public ICollection<Leave> Leaves { get; set; }
    }
}
