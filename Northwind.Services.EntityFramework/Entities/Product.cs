namespace Northwind.Services.EntityFramework.Entities;

public class Product
{
    public Product()
    {
    }

    public long ProductId { get; set; }

    public string? ProductName { get; set; }

    public long? SupplierId { get; set; }

    public long? CategoryId { get; set; }

    public string? QuantityPerUnit { get; set; }

    public float? UnitPrice { get; set; }

    public int? UnitsInStock { get; set; }

    public int? UnitsOnOrder { get; set; }

    public int? ReorderLevel { get; set; }

    public bool? Discontinued { get; set; }

    public Supplier? Supplier { get; set; }

    public Category? Category { get; set; }

    public IList<OrderDetail> OrderDetails { get; init; } = [];
}
