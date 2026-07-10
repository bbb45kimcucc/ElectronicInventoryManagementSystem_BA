using Electronic_Inventory_Management_System.Models.Inventory;
using Electronic_Inventory_Management_System.Models.Sales;
using ElectronicInventoryManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Electronic_Inventory_Management_System.Controllers.Sales
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách toàn bộ Đơn hàng
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product) // Móc luôn tên món hàng trong chi tiết
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        // 2. Lấy chi tiết 1 Đơn hàng
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng này." });
            return order;
        }

        // 3. TẠO ĐƠN HÀNG MỚI (Từ giao diện người dùng gửi xuống)
        // 3. TẠO ĐƠN HÀNG MỚI (Có tích hợp Hiệu ứng Domino ERP)
        // 3. TẠO ĐƠN HÀNG MỚI (Có tích hợp Hiệu ứng Domino ERP)
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            if (order.OrderDetails == null || !order.OrderDetails.Any())
            {
                return BadRequest(new { message = "Đơn hàng phải có ít nhất 1 sản phẩm bên trong." });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal total = 0;
                order.OrderDate = DateTime.Now;
                order.Status = "Pending";

                if (string.IsNullOrEmpty(order.TrackingId))
                {
                    order.TrackingId = "TRK" + DateTime.Now.Ticks.ToString().Substring(8);
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                foreach (var detail in order.OrderDetails)
                {
                    total += detail.Quantity * detail.UnitPrice;

                    var product = await _context.Products.FindAsync(detail.ProductId);
                    if (product == null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = $"Không tìm thấy sản phẩm có ID: {detail.ProductId}" });
                    }

                    // XỬ LÝ LỖI ÉP KIỂU CS0266: Nếu Quantity bị null thì mặc định nó là 0
                    int currentQty = product.Quantity ?? 0;

                    if (currentQty < detail.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = $"Linh kiện '{product.Name}' không đủ hàng! (Kho chỉ còn: {currentQty})" });
                    }

                    // Trừ kho (Cập nhật lại giá trị)
                    product.Quantity = currentQty - detail.Quantity;
                    _context.Entry(product).State = EntityState.Modified;

                    // Ghi Thẻ kho
                    var stockCard = new StockCard
                    {
                        ProductId = detail.ProductId,
                        BeforeQty = currentQty, // Lấy số lượng nguyên bản
                        ChangeQty = -detail.Quantity,
                        AfterQty = currentQty - detail.Quantity, // Lấy số lượng sau khi trừ
                        TransactionDate = DateTime.Now,
                        ReferenceCode = $"ORDER-{order.Id}",
                        Note = "Xuất bán hàng"
                    };
                    _context.StockCards.Add(stockCard);
                }

                order.TotalAmount = total;
                _context.Entry(order).State = EntityState.Modified;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi hệ thống khi tạo đơn hàng!", error = ex.Message });
            }
        }

        // 4. ĐỔI TRẠNG THÁI ĐƠN HÀNG (API đặc biệt cho cái Dropdown React)
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string newStatus)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng." });

            // Cập nhật trạng thái mới
            order.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật trạng thái thành công!", status = order.Status });
        }

        // 5. Xóa đơn hàng
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng." });

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa đơn hàng thành công." });
        }
    }
}