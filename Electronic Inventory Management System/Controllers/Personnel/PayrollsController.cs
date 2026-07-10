using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Electronic_Inventory_Management_System.Models.Personnel;
using ElectronicInventoryManagementSystem.Data;
using ElectronicInventoryManagementSystem.Services;

namespace Electronic_Inventory_Management_System.Controllers.Personnel
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService; 

        public PayrollsController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPayrolls([FromQuery] int month, [FromQuery] int year)
        {
            try
            {
                var userRole = Request.Headers["User-Role"].ToString();
                var userIdString = Request.Headers["User-Id"].ToString();
                int.TryParse(userIdString, out int currentUserId);

                var query = _context.Payrolls
                    .Include(p => p.User)
                    .Where(p => p.Month == month && p.Year == year);

                if (userRole != "Admin" && userRole != "ADMIN")
                {
                    query = query.Where(p => p.UserId == currentUserId);
                }

                var payrolls = await query.ToListAsync();

                var result = payrolls.Select(p => new
                {
                    id = p.Id,
                    userId = p.UserId,
                    user = new { fullName = p.User?.FullName ?? "Chưa rõ" },
                    baseSalary = p.BaseSalary,
                    unpaidLeaveDays = p.UnpaidLeaveDays,
                    totalDeductions = p.TotalDeductions,
                    netSalary = p.NetSalary,
                    status = p.Status
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi Backend:", detail = ex.Message });
            }
        }

        [HttpPost("calculate")]
        public async Task<IActionResult> CalculatePayroll([FromQuery] int month, [FromQuery] int year)
        {
            try
            {
                var existingDrafts = await _context.Payrolls
                    .Where(p => p.Month == month && p.Year == year && p.Status == "Draft")
                    .ToListAsync();
                if (existingDrafts.Any())
                {
                    _context.Payrolls.RemoveRange(existingDrafts);
                }

                var activeUsers = await _context.Users.Where(u => u.IsActive).ToListAsync();
                var monthlySchedules = await _context.WorkSchedules
                    .Where(w => w.WorkDate.Month == month && w.WorkDate.Year == year)
                    .ToListAsync();

                var unpaidLeaves = await _context.LeaveRequests
                    .Where(l => l.Status == "Approved" && l.IsUnpaid == true && l.StartDate.Month == month && l.StartDate.Year == year)
                    .ToListAsync();

                var newPayrolls = new List<Payroll>();

                foreach (var user in activeUsers)
                {
                    var userSchedules = monthlySchedules.Where(s => s.UserId == user.Id).ToList();
                    if (!userSchedules.Any() && user.Role != "Admin") continue;

                    int normalShifts = userSchedules.Count(s => !s.ShiftType.Contains("Chủ Nhật"));
                    int sundayShifts = userSchedules.Count(s => s.ShiftType.Contains("Chủ Nhật"));

                    decimal rateNormal = 200000;
                    decimal rateSunday = 300000;

                    if (user.BaseSalary > 0)
                    {
                        rateNormal = (decimal)user.BaseSalary / 26;
                        rateSunday = rateNormal * 1.5m;
                    }

                    decimal totalSalaryFromShifts = (normalShifts * rateNormal) + (sundayShifts * rateSunday);
                    var userLeaves = unpaidLeaves.Where(l => l.UserId == user.Id).ToList();
                    int totalUnpaidDays = userLeaves.Sum(l => (l.EndDate - l.StartDate).Days + 1);
                    decimal totalDeductions = rateNormal * totalUnpaidDays;

                    decimal netSalary = totalSalaryFromShifts - totalDeductions;

                    newPayrolls.Add(new Payroll
                    {
                        UserId = user.Id,
                        Month = month,
                        Year = year,
                        BaseSalary = totalSalaryFromShifts,
                        UnpaidLeaveDays = totalUnpaidDays,
                        TotalDeductions = totalDeductions,
                        NetSalary = netSalary > 0 ? netSalary : 0,
                        Status = "Draft"
                    });
                }

                _context.Payrolls.AddRange(newPayrolls);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Đã tính lương tháng {month}/{year} thành công!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi tính lương!", detail = ex.Message });
            }
        }

        [HttpPut("{id}/pay")]
        public async Task<IActionResult> PaySalary(int id)
        {
            // Tìm phiếu lương kèm theo thông tin User để lấy Email
            var payroll = await _context.Payrolls.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);

            if (payroll == null) return NotFound("Không tìm thấy phiếu lương!");
            if (payroll.Status == "Paid") return BadRequest("Phiếu lương đã được thanh toán!");

            payroll.Status = "Paid";
            payroll.PaymentDate = DateTime.Now;

            await _context.SaveChangesAsync();

            // Gửi email thông báo cho nhân viên
            try
            {
                string subject = $"Thông báo lương tháng {payroll.Month}/{payroll.Year}";
                string messageBody = $@"
                    <h2>Xin chào {payroll.User.FullName},</h2>
                    <p>Phiếu lương tháng <b>{payroll.Month}/{payroll.Year}</b> của bạn đã được chốt thành công.</p>
                    <p>Số tiền thực nhận: <b>{payroll.NetSalary:N0} VNĐ</b>.</p>
                    <p>Vui lòng kiểm tra tài khoản ngân hàng của bạn.</p>
                    <br/>
                    <p>Trân trọng,<br/>Phòng Nhân Sự</p>";

                await _emailService.SendEmailAsync(payroll.User.Email, subject, messageBody);
            }
            catch (Exception ex)
            {
                // Nếu gửi mail lỗi thì vẫn báo thành công chốt lương nhưng báo lỗi mail
                return Ok(new { message = "Đã chốt lương nhưng không gửi được email!", detail = ex.Message });
            }

            return Ok(new { message = "Đã chốt lương và gửi email thành công!" });
        }
    }
}