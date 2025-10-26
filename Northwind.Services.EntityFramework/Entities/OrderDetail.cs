using Northwind.Services.Repositories;

namespace Northwind.Services.EntityFramework.Entities;

public record OrderDetail
{
    public long OrderId { get; set; }

    public long? ProductId { get; set; }

    public double? UnitPrice { get; set; }

    public long? Quantity { get; set; }

    public double? Discount { get; set; }
}
