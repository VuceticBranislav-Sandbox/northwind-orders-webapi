using Northwind.Services.Repositories;

namespace Northwind.Services.EntityFramework.Entities;

public record Order
{
    public long OrderId { get; set; }

    public string? CustomerId { get; set; }

    public long? EmployeeId { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateTime? RequiredDate { get; set; }

    public DateTime? ShippedDate { get; set; }

    public long? ShipVia { get; set; }

    public double? Freight { get; set; }

    public string? ShipName { get; set; }

    public string? ShipAddress { get; set; }

    public string? ShipCity { get; set; }

    public string? ShipRegion { get; set; }

    public string? ShipPostalCode { get; set; }

    public string? ShipCountry { get; set; }

    public Employee? Employee { get; set; }

    public Customer? Customer { get; set; }

    public Shipper? Shipper { get; set; }

    public IList<OrderDetail> OrderDetails { get; init; } = [];

    internal Services.Repositories.Order ToRepositoryOrder()
    {
        var result = new Services.Repositories.Order(this.OrderId)
        {
            Customer = this.Customer!.ToRepositoryCustomer(),
            Employee = this.Employee!.ToRepositoryEmployee(),
            OrderDate = this.OrderDate ?? DateTime.MinValue,
            RequiredDate = this.RequiredDate ?? DateTime.MinValue,
            ShippedDate = this.ShippedDate,
            Shipper = this.Shipper!.ToRepositoryShipper(),
            Freight = this.Freight ?? 0.0,
            ShipName = this.ShipName ?? string.Empty,
            ShippingAddress = new ShippingAddress(
                this.ShipAddress ?? string.Empty,
                this.ShipCity ?? string.Empty,
                this.ShipRegion,
                this.ShipPostalCode ?? string.Empty,
                this.ShipCountry ?? string.Empty),
        };

        foreach (var detail in this.OrderDetails)
        {
            result.OrderDetails.Add(detail.ToRepositoryOrderDetail(result));
        }

        return result;
    }
}
