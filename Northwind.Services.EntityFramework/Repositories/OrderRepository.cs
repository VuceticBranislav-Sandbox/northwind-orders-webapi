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
            .OrderBy(o => o.OrderId)
            .ToListAsync()
            .ConfigureAwait(false);

        return orders == null
            ? throw new OrderNotFoundException("Order is not found")
            : orders.Select(o => o.ToRepositoryOrder()).ToList();
    }

    public async Task<long> AddOrderAsync(RepositoryOrder order)
    {
        if (order is null)
        {
            throw new RepositoryException();
        }

        foreach (var detail in order.OrderDetails)
        {
            if (detail.Product.Id <= 0)
            {
                throw new RepositoryException("Invalid Product ID.");
            }

            if (detail.UnitPrice < 0)
            {
                throw new RepositoryException("UnitPrice can not be less than zero.");
            }

            if (detail.Quantity <= 0)
            {
                throw new RepositoryException("Quantity can not be zero.");
            }

            if (detail.Discount < 0)
            {
                throw new RepositoryException("Discount can not be negative value.");
            }
        }

        Entities.Order orderDTO = Entities.Order.FromRepositoryOrder(order);

        var existingOrder = await this.context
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
            .FirstOrDefaultAsync(o => o.OrderId == orderDTO.OrderId)
            .ConfigureAwait(false);

        if (existingOrder != null)
        {
            if (existingOrder.OrderDetails.Count > 0)
            {
                this.context.OrderDetails.RemoveRange(existingOrder.OrderDetails);
            }

            existingOrder.CustomerId = orderDTO.CustomerId;
            existingOrder.EmployeeId = orderDTO.EmployeeId;
            existingOrder.OrderDate = orderDTO.OrderDate;
            existingOrder.RequiredDate = orderDTO.RequiredDate;
            existingOrder.ShippedDate = orderDTO.ShippedDate;
            existingOrder.ShipVia = orderDTO.ShipVia;
            existingOrder.Freight = orderDTO.Freight;
            existingOrder.ShipName = orderDTO.ShipName;
            existingOrder.ShipAddress = orderDTO.ShipAddress;
            existingOrder.ShipCity = orderDTO.ShipCity;
            existingOrder.ShipRegion = orderDTO.ShipRegion;
            existingOrder.ShipPostalCode = orderDTO.ShipPostalCode;
            existingOrder.ShipCountry = orderDTO.ShipCountry;

            if (orderDTO.OrderDetails?.Count > 0)
            {
                foreach (var od in orderDTO.OrderDetails)
                {
                    od.OrderId = existingOrder.OrderId;
                }

                this.context.OrderDetails.AddRange(orderDTO.OrderDetails);
            }

            _ = await this.context.SaveChangesAsync().ConfigureAwait(false);
            return existingOrder.OrderId;
        }

        var addedOrders = await this.context.Orders.AddAsync(orderDTO).ConfigureAwait(false);
        _ = await this.context.SaveChangesAsync().ConfigureAwait(false);

        return addedOrders.Entity.OrderId;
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

    public async Task UpdateOrderAsync(RepositoryOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var existingOrder = await this.context
            .Orders
            .Include(o => o.OrderDetails)
            .FirstOrDefaultAsync(o => o.OrderId == order.Id)
            ?? throw new OrderNotFoundException("Order is not found");

        Entities.Order orderDTO = Entities.Order.FromRepositoryOrder(order);

        if (existingOrder.OrderDetails.Count > 0)
        {
            this.context.OrderDetails.RemoveRange(existingOrder.OrderDetails);
        }

        existingOrder.CustomerId = orderDTO.CustomerId;
        existingOrder.EmployeeId = orderDTO.EmployeeId;
        existingOrder.OrderDate = orderDTO.OrderDate;
        existingOrder.RequiredDate = orderDTO.RequiredDate;
        existingOrder.ShippedDate = orderDTO.ShippedDate;
        existingOrder.ShipVia = orderDTO.ShipVia;
        existingOrder.Freight = orderDTO.Freight;
        existingOrder.ShipName = orderDTO.ShipName;
        existingOrder.ShipAddress = orderDTO.ShipAddress;
        existingOrder.ShipCity = orderDTO.ShipCity;
        existingOrder.ShipRegion = orderDTO.ShipRegion;
        existingOrder.ShipPostalCode = orderDTO.ShipPostalCode;
        existingOrder.ShipCountry = orderDTO.ShipCountry;

        if (orderDTO.OrderDetails?.Count > 0)
        {
            foreach (var od in orderDTO.OrderDetails)
            {
                od.OrderId = existingOrder.OrderId;
            }

            this.context.OrderDetails.AddRange(orderDTO.OrderDetails);
        }

        _ = await this.context
            .SaveChangesAsync()
            .ConfigureAwait(false);
    }
}
