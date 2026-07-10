using Electronic_Inventory_Management_System.Models.Personnel;
using ElectronicInventoryManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Electronic_Inventory_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkSchedulesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkSchedulesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LẤY LỊCH LÀM VIỆC (Có phân quyền)
        [HttpGet]
        public async Task<IActionResult> GetSchedules()
        {
            var schedules = await _context.WorkSchedules
                .Select(w => new {
                    Id = w.Id,
                    UserId = w.UserId,
                    UserName = w.User.FullName ?? w.User.Username, // Kéo tên nhân viên ra
                    WorkDate = w.WorkDate,
                    ShiftType = w.ShiftType,
                    Notes = w.Notes
                })
                .ToListAsync();

            return Ok(schedules);
        }

        // 2. TẠO LỊCH MỚI (Logic xịn ở đây)
        [HttpPost]
        public async Task<IActionResult> PostWorkSchedule(WorkSchedule schedule)
        {
            // LOGIC CHẶN: Kiểm tra xem ngày xếp lịch này nhân viên có đang xin nghỉ và đã được duyệt chưa?
            var isOnLeave = await _context.LeaveRequests.AnyAsync(l =>
                l.UserId == schedule.UserId &&
                l.Status == "Approved" &&
                schedule.WorkDate.Date >= l.StartDate.Date &&
                schedule.WorkDate.Date <= l.EndDate.Date);

            if (isOnLeave)
            {
                return BadRequest(new { message = "Lỗi: Nhân viên này đang trong thời gian nghỉ phép đã được duyệt. Không thể xếp ca!" });
            }

            // Nếu không vướng lịch nghỉ thì lưu vào DB
            _context.WorkSchedules.Add(schedule);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xếp lịch thành công!" });
        }

        // 3. XÓA LỊCH (Dành cho Admin nếu lỡ xếp sai)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkSchedule(int id)
        {
            var schedule = await _context.WorkSchedules.FindAsync(id);
            if (schedule == null) return NotFound();

            _context.WorkSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa lịch làm việc" });
        }
        [HttpPost("import-excel")]
        public async Task<IActionResult> ImportExcelSchedules([FromBody] List<ExcelScheduleDto> records)
        {
            if (records == null || records.Count == 0)
                return BadRequest(new { message = "Không có dữ liệu để import!" });

            try
            {
                var newSchedules = new List<WorkSchedule>();
                foreach (var item in records)
                {
                    newSchedules.Add(new WorkSchedule
                    {
                        UserId = item.UserId,
                        WorkDate = item.WorkDate,
                        ShiftType = item.ShiftType,
                        Notes = "Import từ file Excel chấm công"
                    });
                }

                _context.WorkSchedules.AddRange(newSchedules);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Đã import thành công {records.Count} dòng!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi Server: " + ex.Message });
            }
        }
    }
}
public class ExcelScheduleDto
{
    public int UserId { get; set; }
    public DateTime WorkDate { get; set; }
    public string ShiftType { get; set; }
}