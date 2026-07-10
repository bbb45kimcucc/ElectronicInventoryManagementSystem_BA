using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Electronic_Inventory_Management_System.Models.Inventory;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string SKU { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [NotMapped]
    public string? Image { get; set; }

    public int? Quantity { get; set; }

    public int? CurrentStock { get; set; } = 0;

    // cảnh báo sắp hết hàng
    public int MinimumStock { get; set; } = 10;

    // dùng decimal cho tiền
    public decimal AveragePrice { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    // Audit
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public int? CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public Category? Category { get; set; }

    public int? WarehouseId { get; set; }

    [ForeignKey("WarehouseId")]
    public virtual Warehouse? Warehouse { get; set; }

    public int? UnitId { get; set; }

    public int? BrandId { get; set; }

    [ForeignKey("UnitId")]
    public virtual Unit? Unit { get; set; }

    [ForeignKey("BrandId")]
    public virtual Brand? Brand { get; set; }

    public virtual ICollection<ProductImage>? Images { get; set; }
}