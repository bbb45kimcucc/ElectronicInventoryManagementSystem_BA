using Electronic_Inventory_Management_System.Models.Inventory;

public class Unit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public virtual ICollection<Product>? Products { get; set; }
}