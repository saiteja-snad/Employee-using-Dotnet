using System.ComponentModel.DataAnnotations;

namespace Dome4.DTOS
{
    public class EmployeeCreateDTO
    {
        [Required(ErrorMessage = "Employee Name is required")]
        [MaxLength(50)]
        public string EmployeeName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Department { get; set; }

        [Range(10000, 1000000)]
        public decimal Salary { get; set; }
    }
}
