namespace Northwind.Services.EntityFramework.Entities;

public class Shipper
{
    public Shipper()
    {
    }

    public long ShipperId { get; set; }

    public string? CompanyName { get; set; }

    public string? Phone { get; set; }

    internal static Shipper FromRepositoryShipper(Services.Repositories.Shipper shipper)
    {
        ArgumentNullException.ThrowIfNull(shipper);

        return new Shipper
        {
            ShipperId = shipper.Id,
            CompanyName = shipper.CompanyName,
        };
    }

    internal Services.Repositories.Shipper ToRepositoryShipper()
    {
        return new Services.Repositories.Shipper(this.ShipperId)
        {
            CompanyName = this.CompanyName ?? string.Empty,
        };
    }
}
