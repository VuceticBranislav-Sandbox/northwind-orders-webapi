namespace Northwind.Services.EntityFramework.Entities;

public record Shipper
{
    public long ShipperId { get; set; }

    public string? CompanyName { get; set; }

    public string? Phone { get; set; }

    internal Services.Repositories.Shipper ToRepositoryShipper()
    {
        return new Services.Repositories.Shipper(this.ShipperId)
        {
            CompanyName = this.CompanyName ?? string.Empty,
        };
    }
}
