using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopHub.API.Data;
using ShopHub.API.Models;
using ShopHub.API.Repositories;

namespace ShopHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly ShopHubDbContext _context;

    public OrdersController(IOrderRepository orderRepository, ShopHubDbContext context)
    {
        _orderRepository = orderRepository;
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll(CancellationToken ct)
    {
        var orders = await _orderRepository.GetAllAsync(ct);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(id, ct);
        return order is null ? NotFound() : Ok(OrderRepository.MapToDto(order));
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto, CancellationToken ct)
    {
        if (dto.Items.Count == 0)
            return BadRequest(new { message = "Order must contain at least one item." });

        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _context.Products.Where(p => productIds.Contains(p.Id) && p.IsActive).ToListAsync(ct);

        if (products.Count != productIds.Count)
            return BadRequest(new { message = "One or more products not found." });

        var order = new Order { CustomerEmail = dto.CustomerEmail.Trim() };
        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var product = products.First(p => p.Id == item.ProductId);
            if (product.Stock < item.Quantity)
                return BadRequest(new { message = $"Insufficient stock for {product.Name}." });

            product.Stock -= item.Quantity;
            var lineTotal = product.Price * item.Quantity;
            total += lineTotal;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        order.TotalAmount = total;
        order.Status = OrderStatus.Confirmed;

        var created = await _orderRepository.CreateAsync(order, ct);
        var loaded = await _orderRepository.GetByIdAsync(created.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, OrderRepository.MapToDto(loaded!));
    }
}
