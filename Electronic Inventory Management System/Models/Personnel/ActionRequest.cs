using System;
using System.ComponentModel.DataAnnotations;

namespace Electronic_Inventory_Management_System.Models.Personnel
{
    public class ActionRequest
    {
        [Key]
        public int Id { get; set; }

        public string ActionType { get; set; }

        public int TargetId { get; set; }

        // Tên của mục đó cho Admin dễ đọc (VD: "Khách hàng Kim Anh")
        public string Content { get; set; }

        // Lý do xóa (Nhân viên nhập)
        public string? Reason { get; set; }

        // Trạng thái: "Pending" (Chờ duyệt), "Approved" (Đã duyệt), "Rejected" (Từ chối)
        public string Status { get; set; } = "Pending";

        public string? CreatedBy { get; set; } // Email người yêu cầu
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string CreatedByEmail { get; set; } // Email người gửi
        public string SenderName { get; set; }    // Tên người gửi
        public string Department { get; set; }     // Phòng ban
        public string Title { get; set; }          // Tiêu đề yêu cầu
        public string DetailedMessage { get; set; }
    }
}