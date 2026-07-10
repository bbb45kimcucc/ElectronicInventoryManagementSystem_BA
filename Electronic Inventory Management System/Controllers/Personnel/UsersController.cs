using Electronic_Inventory_Management_System.Models.Personnel;
using ElectronicInventoryManagementSystem.Data;
using ElectronicInventoryManagementSystem.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Electronic_Inventory_Management_System.Controllers.Personnel
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // Chỉ Admin xem danh sách nhân viên
        [HttpGet]
        [AdminOnly]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _context.Users.ToListAsync();

            foreach (var user in users)
            {
                user.PasswordHash = "********";
            }

            return Ok(users);
        }

        // Admin xem tất cả, nhân viên chỉ xem chính mình
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var currentUserEmail =
                HttpContext.Session.GetString("UserEmail");

            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            if (AuthHelper.IsAdmin(HttpContext) ||
                user.Email == currentUserEmail)
            {
                user.PasswordHash = "********";
                return Ok(user);
            }

            return StatusCode(403, new
            {
                message = "Bạn không có quyền xem thông tin người khác!"
            });
        }

        // Chỉ Admin được tạo nhân viên
        [HttpPost]
        [AdminOnly]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            if (await _context.Users
                .AnyAsync(u => u.Email == user.Email))
            {
                return BadRequest(new
                {
                    message = "Email đã tồn tại!"
                });
            }

            if (string.IsNullOrEmpty(user.Role))
            {
                user.Role = RoleConstants.Sales;
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            user.PasswordHash = "********";

            return CreatedAtAction(
                nameof(GetUser),
                new { id = user.Id },
                user
            );
        }

        // Chỉ Admin được sửa
        [HttpPut("{id}")]
        [AdminOnly]
        public async Task<IActionResult> PutUser(
            int id,
            User user)
        {
            if (id != user.Id)
            {
                return BadRequest(new
                {
                    message = "ID không khớp."
                });
            }

            var existingUser =
                await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhân viên."
                });
            }

            existingUser.Username = user.Username;
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.Phone = user.Phone;
            existingUser.Department = user.Department;
            existingUser.Role = user.Role;
            existingUser.BaseSalary = user.BaseSalary;
            existingUser.IsActive = user.IsActive;
            existingUser.HireDate = user.HireDate;

            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                existingUser.PasswordHash = user.PasswordHash;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Chỉ Admin được xóa
        [HttpDelete("{id}")]
        [AdminOnly]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user =
                await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            if (await _context.InventoryTickets
                .AnyAsync(t => t.UserId == id))
            {
                return BadRequest(new
                {
                    message =
                        "Không thể xóa nhân viên đã có lịch sử làm việc!"
                });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Xóa thành công."
            });
        }

        // Đăng nhập
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult> Login(
            [FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Email == request.Email &&
                    u.PasswordHash == request.Password);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Sai tài khoản hoặc mật khẩu!"
                });
            }

            if (!user.IsActive)
            {
                return Unauthorized(new
                {
                    message = "Tài khoản đã bị khóa!"
                });
            }

            HttpContext.Session.SetString(
                "UserRole",
                user.Role);

            HttpContext.Session.SetString(
                "UserEmail",
                user.Email);

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Email,
                    user.Email),

                new Claim(
                    ClaimTypes.Role,
                    user.Role)
            };

            var claimsIdentity =
                new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults
                        .AuthenticationScheme);

            var authProperties =
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc =
                        DateTimeOffset.UtcNow
                            .AddMinutes(60)
                };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults
                    .AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            user.PasswordHash = "********";

            return Ok(new
            {
                message = "Đăng nhập thành công!",
                data = user
            });
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults
                    .AuthenticationScheme);

            return Ok(new
            {
                message = "Đã đăng xuất"
            });
        }

        // Tính lương
        [HttpGet("{userId}/calculate-salary")]
        [AdminOnly]
        public async Task<IActionResult>
            CalculateSalary(
                int userId,
                [FromQuery] int month,
                [FromQuery] int year)
        {
            var user =
                await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound(
                    "Không tìm thấy nhân viên!");

            decimal baseSalary =
                user.BaseSalary ?? 0;

            if (baseSalary == 0)
            {
                return Ok(new
                {
                    finalSalary = 0,
                    message =
                        "Nhân viên chưa được thiết lập lương cứng!"
                });
            }

            var approvedLeaves =
                await _context.LeaveRequests
                    .Where(l =>
                        l.UserId == userId &&
                        l.Status == "Approved" &&
                        l.IsUnpaid == true &&
                        l.StartDate.Month == month &&
                        l.StartDate.Year == year)
                    .ToListAsync();

            double totalUnpaidDays = 0;

            foreach (var leave in approvedLeaves)
            {
                totalUnpaidDays +=
                    (leave.EndDate - leave.StartDate)
                    .TotalDays + 1;
            }

            decimal deduction =
                (baseSalary / 26)
                * (decimal)totalUnpaidDays;

            decimal finalSalary =
                baseSalary - deduction;

            if (finalSalary < 0)
                finalSalary = 0;

            return Ok(new
            {
                EmployeeName = user.FullName,
                Department = user.Department,
                BaseSalary = baseSalary,
                TotalUnpaidDays = totalUnpaidDays,
                DeductionAmount =
                    Math.Round(deduction, 0),
                FinalSalary =
                    Math.Round(finalSalary, 0)
            });
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
            = string.Empty;

        public string Password { get; set; }
            = string.Empty;
    }
}