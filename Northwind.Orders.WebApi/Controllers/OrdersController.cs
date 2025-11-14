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

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BriefOrder>>> GetOrdersAsync([FromQuery] int? skip, [FromQuery] int? count)
    {
        IList<Order> orderTasks;
        try
        {
            int skipValue = skip ?? 0;
            int countValue = count ?? 10;
            orderTasks = await this.orderRepository.GetOrdersAsync(skipValue, countValue);

            if (orderTasks == null)
            {
                this.logger.LogWarning("No order found.");
                return new BadRequestResult();
            }

            var result = orderTasks.Select(orderTask =>
            {
                return new BriefOrder()
                {
                    Id = orderTask.Id,
                    EmployeeId = orderTask.Employee.Id,
                    OrderDate = orderTask.OrderDate,
                    RequiredDate = orderTask.RequiredDate,
                    ShippedDate = orderTask.ShippedDate,
                    ShipperId = orderTask.Shipper.Id,
                    Freight = orderTask.Freight,
                    ShipName = orderTask.ShipName,
                    CustomerId = orderTask.Customer.Code.Code,
                    ShipAddress = orderTask.ShippingAddress.Address,
                    ShipCity = orderTask.ShippingAddress.City,
                    ShipRegion = orderTask.ShippingAddress.Region,
                    ShipPostalCode = orderTask.ShippingAddress.PostalCode,
                    ShipCountry = orderTask.ShippingAddress.Country,
                    OrderDetails = orderTask.OrderDetails
                        .Select(s => new BriefOrderDetail()
                        {
                            ProductId = s.Product.Id,
                            UnitPrice = s.UnitPrice,
                            Quantity = s.Quantity,
                            Discount = s.Discount,
                        }).ToList(),
                };
            }).ToList();

            return new ActionResult<IEnumerable<BriefOrder>>(new OkObjectResult(result));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            this.logger.LogWarning(ex, "Invalid parameter skip: {Skip} or count {Count}.", skip, count);
            return new BadRequestResult();
        }
        catch (OrderNotFoundException ex)
        {
            this.logger.LogWarning(ex, "No order found.");
            return new NotFoundResult();
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "An error occurred while retrieving orders");
            return new StatusCodeResult(500);
        }
    }

    [HttpPost]
    public async Task<ActionResult<AddOrder>> AddOrderAsync(BriefOrder order)
    {
        try
        {
            Order repositoryOrder = new Order(order.Id)
            {
                Customer = new Northwind.Services.Repositories.Customer(new CustomerCode(order.CustomerId)),
                Employee = new Northwind.Services.Repositories.Employee(order.EmployeeId),
                OrderDate = order.OrderDate,
                RequiredDate = order.RequiredDate,
                ShippedDate = order.ShippedDate,
                Shipper = new Northwind.Services.Repositories.Shipper(order.ShipperId),
                Freight = order.Freight,
                ShipName = order.ShipName,
                ShippingAddress = new Northwind.Services.Repositories.ShippingAddress(
                    address: order.ShipAddress,
                    city: order.ShipCity,
                    region: order.ShipRegion,
                    postalCode: order.ShipPostalCode,
                    country: order.ShipCountry),
            };

            foreach (var detail in order.OrderDetails)
            {
                repositoryOrder.OrderDetails.Add(new OrderDetail(repositoryOrder)
                {
                    Product = new Product(detail.ProductId),
                    UnitPrice = detail.UnitPrice,
                    Quantity = detail.Quantity,
                    Discount = detail.Discount,
                });
            }

            var orderId = await this.orderRepository.AddOrderAsync(repositoryOrder);

            return new ActionResult<AddOrder>(new OkObjectResult(new AddOrder() { OrderId = orderId }));
        }
        catch (RepositoryException ex)
        {
            this.logger.LogWarning(ex, "Invalid input.");
            return new NotFoundResult();
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "An error occurred while retrieving order with ID {OrderId}.", order.Id);
            return new StatusCodeResult(500);
        }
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

    [HttpPut("{orderId:long}")]
    public async Task<ActionResult> UpdateOrderAsync(long orderId, BriefOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        Order repositoryOrder = new Order(orderId)
        {
            Customer = new Northwind.Services.Repositories.Customer(new CustomerCode(order.CustomerId)),
            Employee = new Northwind.Services.Repositories.Employee(order.EmployeeId),
            OrderDate = order.OrderDate,
            RequiredDate = order.RequiredDate,
            ShippedDate = order.ShippedDate,
            Shipper = new Northwind.Services.Repositories.Shipper(order.ShipperId),
            Freight = order.Freight,
            ShipName = order.ShipName,
            ShippingAddress = new Northwind.Services.Repositories.ShippingAddress(
                    address: order.ShipAddress,
                    city: order.ShipCity,
                    region: order.ShipRegion,
                    postalCode: order.ShipPostalCode,
                    country: order.ShipCountry),
        };

        foreach (var detail in order.OrderDetails)
        {
            repositoryOrder.OrderDetails.Add(new OrderDetail(repositoryOrder)
            {
                Product = new Product(detail.ProductId),
                UnitPrice = detail.UnitPrice,
                Quantity = detail.Quantity,
                Discount = detail.Discount,
            });
        }

        try
        {
            await this.orderRepository.UpdateOrderAsync(repositoryOrder);
            return new NoContentResult();
        }
        catch (OrderNotFoundException e)
        {
            Console.WriteLine(e);
            return new NotFoundResult();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new StatusCodeResult(500);
        }
    }
}
