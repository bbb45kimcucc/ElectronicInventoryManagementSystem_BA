using Electronic_Inventory_Management_System.Models.Inventory;

public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public virtual ICollection<Product>? Products { get; set; }
}