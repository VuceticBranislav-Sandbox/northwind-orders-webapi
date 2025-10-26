namespace Northwind.Services.EntityFramework.Entities;

public record Product
{
    public long ProductId { get; set; }

    public string ProductName { get; set; } = default!;

    public long SupplierId { get; set; }

    public long CategoryId { get; set; }

    public string QuantityPerUnit { get; set; } = default!;

    public float UnitPrice { get; set; }

    public int UnitsInStock { get; set; }

    public int UnitsOnOrder { get; set; }

    public int ReorderLevel { get; set; }

    public bool Discontinued { get; set; }
}
