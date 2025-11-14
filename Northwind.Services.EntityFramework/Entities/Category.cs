namespace Northwind.Services.EntityFramework.Entities;

public class Category
{
    public Category()
    {
    }

    public long CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public string? Description { get; set; }
}
