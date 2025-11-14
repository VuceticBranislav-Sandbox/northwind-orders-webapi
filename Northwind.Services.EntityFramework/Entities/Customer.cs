namespace Northwind.Services.EntityFramework.Entities;

public class Customer
{
    public Customer()
    {
    }

    public string CustomerId { get; set; } = default!;

    public string? CompanyName { get; set; }

    public string? ContactName { get; set; }

    public string? ContactTitle { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Region { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    public string? Phone { get; set; }

    public string? Fax { get; set; }

    internal static Customer FromRepositoryCustomer(Services.Repositories.Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        return new Customer
        {
            CustomerId = customer.Code.Code,
            CompanyName = customer.CompanyName,
        };
    }

    internal Services.Repositories.Customer ToRepositoryCustomer()
    {
        return new Services.Repositories.Customer(new Services.Repositories.CustomerCode(this.CustomerId))
        {
            CompanyName = this.CompanyName ?? string.Empty,
        };
    }
}
