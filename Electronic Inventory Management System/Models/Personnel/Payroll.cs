using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Electronic_Inventory_Management_System.Models.Personnel
{
    public class Payroll
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        // Khóa ngoại nối qua bảng User để biết đây là lương của ai
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required]
        public int Month { get; set; } // Tháng tính lương (VD: 6)

        [Required]
        public int Year { get; set; } // Năm tính lương (VD: 2026)

        [Column(TypeName = "decimal(18,2)")]
        public decimal BaseSalary { get; set; }

        public int UnpaidLeaveDays { get; set; } = 0;

        // Số tiền bị trừ do nghỉ không lương
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDeductions { get; set; } = 0;

        // Tiền thưởng thêm (nếu có)
        [Column(TypeName = "decimal(18,2)")]
        public decimal Bonus { get; set; } = 0;

        // LƯƠNG THỰC LÃNH (BaseSalary - TotalDeductions + Bonus)
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetSalary { get; set; }

        // Trạng thái thanh toán: "Draft" (Nháp), "Paid" (Đã chuyển khoản)
        public string Status { get; set; } = "Draft";

        public DateTime? PaymentDate { get; set; } 
    }
}