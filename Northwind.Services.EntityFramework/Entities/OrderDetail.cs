namespace Northwind.Services.EntityFramework.Entities;

public class OrderDetail
{
    public OrderDetail()
    {
    }

    public long OrderId { get; set; }

    public long ProductId { get; set; }

    public double UnitPrice { get; set; }

    public long Quantity { get; set; }

    public double Discount { get; set; }

    public Product Product { get; set; } = default!;

    public Order? Order { get; set; }

    internal static OrderDetail FromRepositoryOrderDetail(Services.Repositories.OrderDetail od)
    {
        ArgumentNullException.ThrowIfNull(od);

        return new OrderDetail
        {
            OrderId = od.Order.Id,
            ProductId = od.Product.Id,
            UnitPrice = od.UnitPrice,
            Quantity = od.Quantity,
            Discount = od.Discount,
        };
    }

    internal Services.Repositories.OrderDetail ToRepositoryOrderDetail(Services.Repositories.Order order)
    {
        return new Services.Repositories.OrderDetail(order)
        {
            Product = new Services.Repositories.Product(this.ProductId)
            {
                ProductName = this.Product.ProductName ?? string.Empty,
                SupplierId = this.Product.SupplierId ?? 0,
                Supplier = this.Product.Supplier?.CompanyName ?? string.Empty,
                CategoryId = this.Product.CategoryId ?? 0,
                Category = this.Product.Category?.CategoryName ?? string.Empty,
            },
            UnitPrice = this.UnitPrice,
            Quantity = (int)this.Quantity,
            Discount = this.Discount,
        };
    }
}
