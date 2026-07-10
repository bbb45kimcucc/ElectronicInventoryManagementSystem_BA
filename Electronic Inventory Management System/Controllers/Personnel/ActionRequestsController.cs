using Electronic_Inventory_Management_System.Models.Inventory;
using Electronic_Inventory_Management_System.Models.Personnel;
using ElectronicInventoryManagementSystem.Data;
using ElectronicInventoryManagementSystem.Helpers;
using ElectronicInventoryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;

namespace Electronic_Inventory_Management_System.Controllers.Personnel
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ActionRequestsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public ActionRequestsController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActionRequest>>> GetRequests()
        {
            return await _context.ActionRequests
                .OrderBy(r => r.Status == "Pending" ? 0 : 1)
                .ThenByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> RequestDelete([FromBody] ActionRequest request)
        {
            request.Status = "Pending";
            request.CreatedAt = DateTime.Now;
            request.CreatedByEmail = HttpContext.Session.GetString("UserEmail") ?? "staff@company.com";

            _context.ActionRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã gửi yêu cầu. Vui lòng đợi Admin phê duyệt!" });
        }

        [HttpPost("approve/{id}")]
        [AdminOnly]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            var request = await _context.ActionRequests.FindAsync(id);
            if (request == null || request.Status != "Pending")
                return BadRequest(new { message = "Yêu cầu không hợp lệ hoặc đã xử lý." });

            // ... Logic xóa dữ liệu (giữ nguyên như cũ của bạn) ...
            // [Code xử lý xóa Customer/Ticket/Warehouse nằm ở đây]

            request.Status = "Approved";
            await _context.SaveChangesAsync();

            // Gửi email thông báo DUYỆT chi tiết
            try
            {
                string body = $@"
                    <div style='font-family: Arial; padding: 20px; border: 1px solid #ddd;'>
                        <h2 style='color: #27ae60;'>Yêu cầu đã được phê duyệt</h2>
                        <p>Kính gửi <b>{request.SenderName}</b>,</p>
                        <p>Phòng ban: <b>{request.Department}</b></p>
                        <p>Tiêu đề: <b>{request.Title}</b></p>
                        <p>Nội dung chi tiết: <i>{request.DetailedMessage}</i></p>
                        <hr/>
                        <p style='color: green;'>Kết quả: Yêu cầu của bạn đã được duyệt thành công.</p>
                    </div>";
                await _emailService.SendEmailAsync(request.CreatedByEmail, $"Thông báo: {request.Title} - Đã duyệt", body);
            }
            catch { }

            return Ok(new { message = "Đã phê duyệt thành công!" });
        }

        [HttpPost("reject/{id}")]
        [AdminOnly]
        public async Task<IActionResult> RejectRequest(int id)
        {
            var request = await _context.ActionRequests.FindAsync(id);
            if (request == null || request.Status != "Pending")
                return BadRequest(new { message = "Yêu cầu không hợp lệ." });

            request.Status = "Rejected";
            await _context.SaveChangesAsync();

            // Gửi email thông báo TỪ CHỐI chi tiết
            try
            {
                // SỬA LẠI: Dùng thuộc tính của 'request' chứ không dùng 'req' (vì 'req' chỉ có trong hàm SendCustomNotification)
                string body = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                        <h2 style='color: #c0392b;'>Thông báo từ chối yêu cầu</h2>
                        <p>Kính gửi <b>{request.SenderName}</b>,</p>
                        <p>Yêu cầu: <b>{request.Title}</b> đã bị Admin từ chối.</p>
                        <p style='background-color: #f9f9f9; padding: 10px; border-left: 5px solid #c0392b;'>
                            Nội dung chi tiết: <i>{request.DetailedMessage}</i>
                        </p>
                        <p>Vui lòng liên hệ Admin để biết thêm chi tiết.</p>
                        <br/>
                        <p>Trân trọng,<br/><b>Ban Quản Trị</b></p>
                    </div>";

                await _emailService.SendEmailAsync(request.CreatedByEmail, $"Thông báo: {request.Title} - Bị từ chối", body);
            }
            catch { }

            return Ok(new { message = "Đã từ chối yêu cầu." });
        }
        [HttpPost("send-custom-notification")]
        [AdminOnly]
        public async Task<IActionResult> SendCustomNotification([FromBody] NotificationRequest req)
        {
            try
            {
                List<string> targetEmails = new List<string>();

                if (req.ToEmail == "ALL")
                {
                    // Lấy tất cả email từ bảng User
                    targetEmails = await _context.Users
                        .Where(u => u.IsActive)
                        .Select(u => u.Email)
                        .ToListAsync();
                }
                else
                {
                    targetEmails.Add(req.ToEmail);
                }

                string body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                <h2 style='color: #2c3e50;'>{req.Subject}</h2>
                <p>Kính gửi bạn <b>{req.RecipientName}</b>,</p> 
                <p>Nội dung: <b>{req.Message}</b></p>
                <hr/>
                <p>Trân trọng,<br/><b>{req.SenderName}</b> - <b>{req.Department}</b></p>
            </div>";

                // Gửi cho từng người hoặc gửi danh sách tùy vào EmailService của bạn
                foreach (var email in targetEmails)
                {
                    await _emailService.SendEmailAsync(email, req.Subject, body);
                }

                return Ok(new { message = $"Đã gửi thông báo cho {targetEmails.Count} nhân viên!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi gửi mail: " + ex.Message });
            }
        }
        // Chỉ cần khai báo class này ở cuối file là được
        public class NotificationRequest
        {
            public string ToEmail { get; set; }
            public string Subject { get; set; }
            public string RecipientName { get; set; }
            public string Message { get; set; }
            public string SenderName { get; set; }
            public string Department { get; set; }
        }
    }
}