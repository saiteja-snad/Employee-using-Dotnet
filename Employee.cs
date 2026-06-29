using System.ComponentModel.DataAnnotations;

namespace Dome4.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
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

