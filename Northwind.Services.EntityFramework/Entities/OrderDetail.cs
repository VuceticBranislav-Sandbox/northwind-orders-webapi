namespace Northwind.Services.EntityFramework.Entities;

public record OrderDetail
{
    public long OrderId { get; set; }

    public long ProductId { get; set; }

    public double UnitPrice { get; set; }

    public long Quantity { get; set; }

    public double Discount { get; set; }

    public Product Product { get; set; } = default!;

    public Order? Order { get; set; }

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
