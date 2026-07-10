using Electronic_Inventory_Management_System.Models.Personnel;
using ElectronicInventoryManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Electronic_Inventory_Management_System.Controllers.Personnel
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LeaveRequestsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. API: Nhân viên gửi đơn xin nghỉ
        [HttpPost]
        public async Task<IActionResult> CreateLeaveRequest(LeaveRequest request)
        {
            request.Status = "Pending"; // Luôn bắt đầu bằng Chờ duyệt
            _context.LeaveRequests.Add(request);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Gửi đơn xin nghỉ thành công, chờ sếp duyệt nha!" });
        }

        // 2. API: Lấy danh sách đơn nghỉ (Dành cho trang quản lý của Admin)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.LeaveRequests.Include(l => l.User).ToListAsync();
            return Ok(list);
        }

        // 3. API: Sếp Duyệt hoặc Từ chối đơn nghỉ
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string newStatus)
        {
            var request = await _context.LeaveRequests.FindAsync(id);
            if (request == null) return NotFound("Không tìm thấy đơn này!");

            if (newStatus != "Approved" && newStatus != "Rejected")
                return BadRequest("Trạng thái không hợp lệ!");

            request.Status = newStatus;
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Đã cập nhật trạng thái đơn thành: {newStatus}" });
        }
    }
}
