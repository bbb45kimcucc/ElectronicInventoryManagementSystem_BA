using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Electronic_Inventory_Management_System.Models.Personnel
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [StringLength(255)]
        public string? PasswordHash { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Role { get; set; } = "Sales";

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(20)]
        public string? EmployeeCode { get; set; }

        public DateTime? HireDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? BaseSalary { get; set; }

        [StringLength(100)]
        public string? Department { get; set; }

        public bool IsActive { get; set; } = true;
    }
}