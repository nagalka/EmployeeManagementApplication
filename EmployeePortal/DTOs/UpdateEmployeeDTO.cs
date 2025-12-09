using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.DTOs
{
    public class UpdateEmployeeDTO
    {
        [Required]
        public int EmployeeID { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? Department { get; set; }

        public string? Position { get; set; }

        [Required]
        public DateTime HireDate { get; set; }

        [Range(0, 999999.99)]
        public decimal? Salary { get; set; }

        public bool IsActive { get; set; }
    }
}
