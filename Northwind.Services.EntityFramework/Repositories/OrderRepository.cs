using Microsoft.EntityFrameworkCore;
using Northwind.Services.EntityFramework.Entities;
using Northwind.Services.Repositories;
using RepositoryOrder = Northwind.Services.Repositories.Order;

namespace Northwind.Services.EntityFramework.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly NorthwindContext context;

    public OrderRepository(NorthwindContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.context = context;
    }

    public async Task<RepositoryOrder> GetOrderAsync(long orderId)
    {
        var order = await this.context
            .Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.Shipper)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                    .ThenInclude(p => p.Supplier)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                    .ThenInclude(p => p.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrderId == orderId)
            .ConfigureAwait(false);

        return order == null
            ? throw new OrderNotFoundException("Order is not found")
            : order.ToRepositoryOrder();
    }

    public async Task<IList<RepositoryOrder>> GetOrdersAsync(int skip, int count)
    {
        if (skip < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(skip), "Skip value must be non-negative.");
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Count value must be positive.");
        }

        var orders = await this.context
            .Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.Shipper)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                    .ThenInclude(p => p.Supplier)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                    .ThenInclude(p => p.Category)
            .AsNoTracking()
            .Skip(skip)
            .Take(count)
            .ToListAsync()
            .ConfigureAwait(false);

        return orders == null
            ? throw new OrderNotFoundException("Order is not found")
            : orders.Select(o => o.ToRepositoryOrder()).ToList();
    }

    public Task<long> AddOrderAsync(RepositoryOrder order)
    {
        throw new NotImplementedException();
    }

    public async Task RemoveOrderAsync(long orderId)
    {
        var order = await this.context
            .Orders
            .FindAsync(orderId)
            .ConfigureAwait(false)
            ?? throw new OrderNotFoundException("Order is not found");

        var orderDetails = await this.context.OrderDetails
            .Where(od => od.OrderId == orderId)
            .ToListAsync()
            .ConfigureAwait(false);

        if (orderDetails.Count > 0)
        {
            this.context.OrderDetails.RemoveRange(orderDetails);
        }

        _ = this.context.Orders.Remove(order);
        _ = await this.context.SaveChangesAsync().ConfigureAwait(false);
    }

    public Task UpdateOrderAsync(RepositoryOrder order)
    {
        throw new NotImplementedException();
    }
}
