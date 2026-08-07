using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.ViewModels
{
    public class EmployeeVM
    {
        [Required]
        public string EmployeeName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Mobile { get; set; }

        public string Gender { get; set; }

        public string Department { get; set; }

        public decimal Salary { get; set; }

        public string Address { get; set; }
       
    }
}
