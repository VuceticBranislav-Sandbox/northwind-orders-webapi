namespace Northwind.Services.EntityFramework.Entities;

public class Employee
{
    public Employee()
    {
    }

    public long EmployeeId { get; set; }

    public string? LastName { get; set; }

    public string? FirstName { get; set; }

    public string? Title { get; set; }

    public string? TitleOfCourtesy { get; set; }

    public DateTime? BirthDate { get; set; }

    public DateTime? HireDate { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Region { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    public string? HomePhone { get; set; }

    public string? Extension { get; set; }

    public string? Notes { get; set; }

    public long? ReportsTo { get; set; }

    public Employee? Manager { get; set; }

    public ICollection<Employee> Subordinates { get; init; } = [];

    public string? PhotoPath { get; set; }

    internal static Employee FromRepositoryEmployee(Services.Repositories.Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        return new Employee
        {
            EmployeeId = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Country = employee.Country,
        };
    }

    internal Services.Repositories.Employee ToRepositoryEmployee()
    {
        return new Services.Repositories.Employee(this.EmployeeId)
        {
            FirstName = this.FirstName ?? string.Empty,
            LastName = this.LastName ?? string.Empty,
            Country = this.Country ?? string.Empty,
        };
    }
}
