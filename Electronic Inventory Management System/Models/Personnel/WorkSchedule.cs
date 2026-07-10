namespace Electronic_Inventory_Management_System.Models.Personnel
{
    public class WorkSchedule
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Mã nhân viên
        public DateTime WorkDate { get; set; } // Ngày làm việc
        public string ShiftType { get; set; } // Loại ca (Ca Sáng, Ca Chiều, Ca Đêm)
        public User? User { get; set; }
        public string? Notes { get; set; }
    }
}
