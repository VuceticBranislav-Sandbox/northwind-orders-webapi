using Microsoft.AspNetCore.Mvc;
using Northwind.Orders.WebApi.Models;
using Northwind.Services.Repositories;

namespace Northwind.Orders.WebApi.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderRepository orderRepository;
    private readonly ILogger<OrdersController> logger;

    public OrdersController(IOrderRepository orderRepository, ILogger<OrdersController> logger)
    {
        this.orderRepository = orderRepository;
        this.logger = logger;
    }

    [HttpGet("{orderId:long}")]
    public async Task<ActionResult<FullOrder>> GetOrderAsync(long orderId)
    {
        Order orderTask;
        try
        {
            orderTask = await this.orderRepository.GetOrderAsync(orderId);
        }
        catch (OrderNotFoundException ex)
        {
            this.logger.LogWarning(ex, "Order with ID {OrderId} not found.", orderId);
            return new ActionResult<FullOrder>(new NotFoundResult());
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "An error occurred while retrieving order with ID {OrderId}.", orderId);
            return new ActionResult<FullOrder>(new StatusCodeResult(500));
        }

        FullOrder order = new FullOrder()
        {
            Id = orderTask.Id,
            Customer = new Models.Customer()
            {
                Code = orderTask.Customer.Code.Code,
                CompanyName = orderTask.Customer.CompanyName,
            },
            Employee = new Models.Employee()
            {
                Id = orderTask.Employee.Id,
                FirstName = orderTask.Employee.FirstName,
                LastName = orderTask.Employee.LastName,
                Country = orderTask.Employee.Country,
            },
            OrderDate = orderTask.OrderDate,
            RequiredDate = orderTask.RequiredDate,
            ShippedDate = orderTask.ShippedDate,
            Shipper = new Models.Shipper()
            {
                Id = orderTask.Shipper.Id,
                CompanyName = orderTask.Shipper.CompanyName,
            },
            Freight = orderTask.Freight,
            ShipName = orderTask.ShipName,
            ShippingAddress = new Models.ShippingAddress()
            {
                Address = orderTask.ShippingAddress.Address,
                City = orderTask.ShippingAddress.City,
                Region = orderTask.ShippingAddress.Region,
                PostalCode = orderTask.ShippingAddress.PostalCode,
                Country = orderTask.ShippingAddress.Country,
            },
            OrderDetails = orderTask.OrderDetails
            .Select(s => new FullOrderDetail()
            {
                ProductId = s.Product.Id,
                ProductName = s.Product.ProductName,
                CategoryId = s.Product.CategoryId,
                CategoryName = s.Product.Category,
                SupplierId = s.Product.SupplierId,
                SupplierCompanyName = s.Product.Supplier,
                UnitPrice = s.UnitPrice,
                Quantity = s.Quantity,
                Discount = s.Discount,
            })
            .ToList(),
        };

        return new ActionResult<FullOrder>(new OkObjectResult(order));
    }

    public Task<ActionResult<IEnumerable<BriefOrder>>> GetOrdersAsync(int? skip, int? count)
    {
        throw new NotImplementedException();
    }

    public Task<ActionResult<AddOrder>> AddOrderAsync(BriefOrder order)
    {
        throw new NotImplementedException();
    }

    [HttpDelete("{orderId:long}")]
    public async Task<ActionResult> RemoveOrderAsync(long orderId)
    {
        try
        {
            await this.orderRepository.RemoveOrderAsync(orderId);
        }
        catch (OrderNotFoundException ex)
        {
            this.logger.LogWarning(ex, "Order with ID {OrderId} not found.", orderId);
            return new NotFoundResult();
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "An error occurred while retrieving order with ID {OrderId}.", orderId);
            return new StatusCodeResult(500);
        }

        return new NoContentResult();
    }

    public Task<ActionResult> UpdateOrderAsync(long orderId, BriefOrder order)
    {
        throw new NotImplementedException();
    }
}
