using System.ComponentModel.DataAnnotations;

namespace Electronic_Inventory_Management_System.Models.Sales;

public class Customer
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Tiền mặt";
    public string? Email { get; set; }
    public string? Phone { get; set; }
}