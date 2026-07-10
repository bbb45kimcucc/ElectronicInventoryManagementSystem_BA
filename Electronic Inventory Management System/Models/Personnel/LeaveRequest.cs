using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Electronic_Inventory_Management_System.Models.Personnel
{
    public class LeaveRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        // Khóa ngoại liên kết ngược lại bảng User để biết ai xin nghỉ
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required]
        public DateTime StartDate { get; set; } // Ngày bắt đầu nghỉ

        [Required]
        public DateTime EndDate { get; set; } // Ngày kết thúc nghỉ

        public string? Reason { get; set; } // Lý do nghỉ

        // Trạng thái đơn: "Pending" (Chờ duyệt), "Approved" (Đã duyệt), "Rejected" (Từ chối)
        public string Status { get; set; } = "Pending";

        // Mặc định là nghỉ không lương để mốt hệ thống tự trừ tiền
        public bool IsUnpaid { get; set; } = true;
    }
}
