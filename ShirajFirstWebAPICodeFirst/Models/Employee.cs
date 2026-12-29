using System.ComponentModel.DataAnnotations;

namespace ShirajFirstWebAPICodeFirst.Models
{
    public class Employee
    {

        [Key]
        public int EmpId { get; set; }

        [Required]
        public string? EmpName { get; set; }

        [Required]
        public string? EmpEmail { get; set; }

        [Required]

        public string? EmpPhone { get; set; }

        [Required]
        public double Salary { get; set; }

        public string? Address { get; set; }
    }
}
