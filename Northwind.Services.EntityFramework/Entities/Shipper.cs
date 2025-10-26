namespace Northwind.Services.EntityFramework.Entities;

public record Shipper
{
    public long ShipperId { get; set; }

    public string CompanyName { get; set; } = default!;

    public string Phone { get; set; } = default!;
}
